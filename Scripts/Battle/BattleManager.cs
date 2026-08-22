using Godot;
using System;
using System.Collections.Generic;

public partial class BattleManager : Node
{
    private List<CharacterBattle> _playerParty = new List<CharacterBattle>();
    private List<EnemyBattle> _enemies = new List<EnemyBattle>();
    private List<CharacterBattle> _waitingForAction = new List<CharacterBattle>();
    
    private Control _actionMenuContainer;
    private Control _statusUIContainer;
    private Camera3D _camera;

    private TargetingSystem _targetingSystem;

    [Signal] public delegate void CharacterReadyEventHandler(CharacterBattle character);
    [Signal] public delegate void BattleEndedEventHandler(bool playerWon);

    public override void _Ready()
    {
        CallDeferred(nameof(RegisterAll));
    }

    private void RegisterAll()
    {
        foreach (Node child in GetChildren())
        {
            if (child is CharacterBattle character)
            {
                RegisterPlayer(character);
                GD.Print($"Registered player: {character.Stats.CharacterName}");
            }
            else if (child is EnemyBattle enemy)
            {
                RegisterEnemy(enemy);
                enemy.Initialize(GetPlayerParty(), this);
                GD.Print($"Registered enemy: {enemy.Stats.CharacterName}");
            }
            else if (child is CanvasLayer canvasLayer)
            {
                _actionMenuContainer = canvasLayer.GetNode<Control>("ActionMenuContainer");
            }
        }

        // Cari kamera
        _camera = GetTree().Root.FindChild("Camera3D", true, false) as Camera3D;
        GD.Print($"Camera found: {(_camera != null ? _camera.Name : "NULL")}");

        // Setup targeting system — hanya sekali!
        _targetingSystem = new TargetingSystem();
        AddChild(_targetingSystem);
        _targetingSystem.Initialize(this, _camera);

        // Buat status UI tiap karakter
        foreach (var character in _playerParty)
        {
            CharacterStatusUI statusUI = new CharacterStatusUI();
            _actionMenuContainer.GetParent<CanvasLayer>().AddChild(statusUI);
            statusUI.Initialize(character, _camera);
        }

        // Setup encounter manager
        var encounterManager = GetNode<EncounterManager>("EncounterManager");
        if (encounterManager != null)
        {
            encounterManager.Initialize(this);
            encounterManager.SetupEncounter();
        }

        // Spawn battle end UI
        BattleEndUI battleEndUI = new BattleEndUI();
        _actionMenuContainer.GetParent<CanvasLayer>().AddChild(battleEndUI);
        battleEndUI.Initialize(this);
    }
    public void RegisterEnemy(EnemyBattle enemy)
    {
        _enemies.Add(enemy);
    }

    public void RegisterPlayer(CharacterBattle character)
    {
        _playerParty.Add(character);
        character.ATBFull += OnATBFull;
    }

    private void OnATBFull(CharacterBattle character)
    {
        if (!_waitingForAction.Contains(character))
        {
            _waitingForAction.Add(character);
            EmitSignal(SignalName.CharacterReady, character);
            SpawnActionMenu(character);
        }
    }

    private void SpawnActionMenu(CharacterBattle character)
    {
        if (_actionMenuContainer == null || _camera == null) return;

        // Konversi posisi 3D karakter ke posisi 2D layar
        Vector2 screenPos = _camera.UnprojectPosition(character.GlobalPosition);

        ActionMenu menu = new ActionMenu();
        _actionMenuContainer.AddChild(menu);
        menu.Initialize(character, this);
        menu.SetScreenPosition(screenPos + new Vector2(20, -50));
    }    

    public void ExecuteAttack(CharacterBattle attacker, EnemyBattle target)
    {
        float attack = attacker.Stats.Attack;
        target.TakeDamage((int)attack);
        GD.Print($"{attacker.Stats.CharacterName} attacks {target.Stats.CharacterName} for {(int)attack} damage!");
        CheckBattleEnd();
    }

    public void ExecuteMove(CharacterBattle character, int newSlot)
    {
        if (!_waitingForAction.Contains(character)) return;

        CharacterBattle other = _playerParty.Find(c => c.PositionSlot == newSlot);
        
        if (other != null)
        {
            // Tukar posisi slot
            int tempSlot = character.PositionSlot;
            character.PositionSlot = newSlot;
            other.PositionSlot = tempSlot;

            // Tukar posisi 3D dengan tween cepat
            Vector3 posA = character.GlobalPosition;
            Vector3 posB = other.GlobalPosition;

            var tweenA = character.CreateTween();
            tweenA.TweenProperty(character, "global_position", posB, 0.15f);

            var tweenB = other.CreateTween();
            tweenB.TweenProperty(other, "global_position", posA, 0.15f);
        }
        else
        {
            // Slot kosong — pindah langsung
            // Cari posisi slot tujuan dari karakter lain sebagai referensi
            GD.Print($"{character.Stats.CharacterName} moved to slot {newSlot}");
            character.PositionSlot = newSlot;
        }

        character.ConsumeATB(character.Stats.ATBMax * 0.5f);
        _waitingForAction.Remove(character);
    }

    public void ExecuteDefend(int positionSlot)
    {
        CharacterBattle character = _playerParty.Find(c => c.PositionSlot == positionSlot);
        GD.Print($"Slot {positionSlot} → found: {(character != null ? character.Stats.CharacterName : "NULL")}");
        character?.StartDefend();
    }

    public void StartTargetingEnemies(CharacterBattle attacker, Action<EnemyBattle> onTargetSelected, Action onCancelled = null)
    {
        List<Node3D> targets = new List<Node3D>();
        foreach (var enemy in _enemies)
            if (enemy.IsAlive) targets.Add(enemy);

        _targetingSystem.StartTargeting(targets, (node) =>
        {
            if (node is EnemyBattle enemy)
                onTargetSelected?.Invoke(enemy);
        }, onCancelled);
    }
    public void StartTargetingAllies(CharacterBattle attacker, Action<CharacterBattle> onTargetSelected)
    {
        List<Node3D> targets = new List<Node3D>();
        foreach (var ally in _playerParty)
            if (ally.IsAlive) targets.Add(ally);

        _targetingSystem.StartTargeting(targets, (node) =>
        {
            if (node is CharacterBattle ally)
                onTargetSelected?.Invoke(ally);
        });
    }

    public void CancelTargeting()
    {
        _targetingSystem?.CancelTargeting();
    }

    private void CheckBattleEnd()
    {
        GD.Print($"Enemy count: {_enemies.Count}");
        foreach (var e in _enemies)
            GD.Print($"  {e.Stats?.CharacterName} IsAlive: {e.IsAlive} IsInstanceValid: {GodotObject.IsInstanceValid(e)}");
            
        bool allEnemiesDead = _enemies.TrueForAll(e => !e.IsAlive);
        GD.Print($"All enemies dead: {allEnemiesDead}");
        
        if (allEnemiesDead)
            EmitSignal(SignalName.BattleEnded, true);
    }   
    
    public List<CharacterBattle> GetPlayerParty() => _playerParty;
    public List<EnemyBattle> GetEnemies() => _enemies;
    public List<CharacterBattle> GetWaitingCharacters() => _waitingForAction;
}