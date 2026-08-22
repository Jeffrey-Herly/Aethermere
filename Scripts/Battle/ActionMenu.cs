using Godot;
using System;
using System.Collections.Generic;

public partial class ActionMenu : Control
{
    private CharacterBattle _character;
    private BattleManager _battleManager;
    private VBoxContainer _buttonContainer;
    private string _currentAction = "";

    private bool _isMoveMode = false;

    public void Initialize(CharacterBattle character, BattleManager battleManager)
    {
        _character = character;
        _battleManager = battleManager;

        _buttonContainer = new VBoxContainer();
        AddChild(_buttonContainer);

        AddButton("Attack", OnAttackPressed);
        AddButton("Skill", OnSkillPressed);
        AddButton("Item", OnItemPressed);
        AddButton("Ability", OnAbilityPressed);
        AddButton("Move", OnMovePressed);
    }

    private void AddButton(string label, Action pressed)
    {
        Button btn = new Button();
        btn.Text = label;
        btn.Pressed += pressed;
        _buttonContainer.AddChild(btn);
    }

    public void SetScreenPosition(Vector2 position)
    {
        Position = position;
    }

    // Cancel targeting dan tampilkan menu lagi
    private void CancelAndShowMenu()
    {
        _battleManager.CancelTargeting();
        Visible = true;
        _currentAction = "";
    }

    private void OnAttackPressed()
    {
        // Kalau sedang targeting aksi lain, cancel dulu
        _battleManager.CancelTargeting();
        _currentAction = "Attack";
        GD.Print($"{_character.Stats.CharacterName} chose Attack — select target");

        _battleManager.StartTargetingEnemies(_character, (target) =>
        {
            _battleManager.ExecuteAttack(_character, target);
            _battleManager.GetWaitingCharacters().Remove(_character);
            _character.ConsumeATB();
            QueueFree();
        }, CancelAndShowMenu);
    }

    private void OnSkillPressed()
    {
        _battleManager.CancelTargeting();
        _currentAction = "Skill";
        GD.Print($"{_character.Stats.CharacterName} chose Skill");
        _character.ConsumeATB();
        _battleManager.GetWaitingCharacters().Remove(_character);
        QueueFree();
    }

    private void OnItemPressed()
    {
        _battleManager.CancelTargeting();
        _currentAction = "Item";
        GD.Print($"{_character.Stats.CharacterName} chose Item");
        _character.ConsumeATB();
        _battleManager.GetWaitingCharacters().Remove(_character);
        QueueFree();
    }

    private void OnAbilityPressed()
    {
        _battleManager.CancelTargeting();
        _currentAction = "Ability";
        GD.Print($"{_character.Stats.CharacterName} chose Ability");
        _character.ConsumeATB();
        _battleManager.GetWaitingCharacters().Remove(_character);
        QueueFree();
    }

    private void ExecuteMove(int targetSlot)
    {
        _isMoveMode = false;
        _battleManager.ExecuteMove(_character, targetSlot);
        _battleManager.GetWaitingCharacters().Remove(_character);
        QueueFree();
    }


    private void OnMovePressed()
    {
        _battleManager.CancelTargeting();
        _isMoveMode = true;
        GD.Print($"{_character.Stats.CharacterName} — select move target (1/2/3/4 or click)");
        
        // Targeting allies dengan pointer
        _battleManager.StartTargetingAllies(_character, (target) =>
        {
            if (target == _character) 
            {
                // Klik diri sendiri → cancel
                _isMoveMode = false;
                return;
            }
            ExecuteMove(target.PositionSlot);
        });
    }



}