using Godot;
using System.Collections.Generic;

public partial class EnemyBattle : Node3D
{
    [Export] public CharacterStats Stats { get; set; }
    
    // ATB musuh
    public float ATBCurrent { get; private set; } = 0f;
    public bool IsATBFull => ATBCurrent >= Stats.ATBMax;
    public bool IsAlive => Stats.CurrentHP > 0;

    private bool _isDead = false;


    // Daftar target (player party)
    private List<CharacterBattle> _targets = new List<CharacterBattle>();
    private BattleManager _battleManager;

    [Signal] public delegate void EnemyATBFullEventHandler(EnemyBattle enemy);
    [Signal] public delegate void EnemyDiedEventHandler(EnemyBattle enemy);


    public void Initialize(List<CharacterBattle> targets, BattleManager battleManager)
    {
        _targets = targets;
        _battleManager = battleManager;
    }

    public override void _Process(double delta)
    {
        if (_isDead) return;
        if (!IsAlive) return;


        float dt = (float)delta;
        float atbSpeed = Stats.Speed;

        if (!IsATBFull)
        {
            ATBCurrent += atbSpeed * dt;
            if (ATBCurrent >= Stats.ATBMax)
            {
                ATBCurrent = Stats.ATBMax;
                EmitSignal(SignalName.EnemyATBFull, this);
                ExecuteAction();
            }
        }
    }

    private void ExecuteAction()
    {
        List<CharacterBattle> aliveTargets = _targets.FindAll(t => t.IsAlive);
        GD.Print($"{Stats.CharacterName} looking for targets: {aliveTargets.Count} alive");
        if (aliveTargets.Count == 0) return;

        // Fix: pakai aliveTargets.Count - 1 bukan aliveTargets.Count
        int randomIndex = (int)GD.RandRange(0, aliveTargets.Count - 1);
        CharacterBattle target = aliveTargets[randomIndex];

        PerformAttack(target);
        ATBCurrent = 0f;
    }
    public virtual void PerformAttack(CharacterBattle target)
    {
        GD.Print($"{Stats.CharacterName} attacks {target.Stats.CharacterName}!");

        if (target.IsDefending)
        {
            // Parry sukses!
            target.OnParrySuccess();
            GD.Print($"Parry! {target.Stats.CharacterName} blocked the attack!");
        }
        else
        {
            // Hit normal
            float attack = Stats.Attack;
            target.TakeDamage((int)attack);
            GD.Print($"{target.Stats.CharacterName} took {Stats.Attack} damage! HP: {target.Stats.CurrentHP}");
        }
    }

    public void TakeDamage(int damage)
    {
        Stats.CurrentHP = Mathf.Max(0, Stats.CurrentHP - damage);
        GD.Print($"{Stats.CharacterName} took {damage} damage! HP: {Stats.CurrentHP}");
        
        if (Stats.CurrentHP <= 0)
            OnDeath();
    }

    private void OnDeath()
    {
        _isDead = true;
        GD.Print($"{Stats.CharacterName} defeated!");
        EmitSignal(SignalName.EnemyDied, this);
        QueueFree();
    }
}