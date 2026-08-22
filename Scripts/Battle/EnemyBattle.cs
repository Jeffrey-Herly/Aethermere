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

    private EnemyAttackAnimator _animator;

    private bool _isAttacking = false;


    public override void _Ready()
    {
        _animator = new EnemyAttackAnimator();
        AddChild(_animator);
        _animator.Initialize(this);
    }


    public void Initialize(List<CharacterBattle> targets, BattleManager battleManager)
    {
        _targets = targets;
        _battleManager = battleManager;
    }

    public override void _Process(double delta)
    {
        if (_isDead || _isAttacking) return; // tambah _isAttacking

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
        _isAttacking = true; // set di sini dulu!
        
        List<CharacterBattle> aliveTargets = _targets.FindAll(t => t.IsAlive);
        if (aliveTargets.Count == 0)
        {
            _isAttacking = false;
            return;
        }

        int randomIndex = (int)GD.RandRange(0, aliveTargets.Count - 1);
        CharacterBattle target = aliveTargets[randomIndex];

        AttackData attack = null;
        if (Stats.Attacks != null && Stats.Attacks.Count > 0)
        {
            int attackIndex = (int)GD.RandRange(0, Stats.Attacks.Count - 1);
            attack = Stats.Attacks[attackIndex];
        }

        GD.Print($"Attack selected: {(attack != null ? attack.AttackName : "NULL")}");
        PerformAttack(target, attack);
    }
    public virtual void PerformAttack(CharacterBattle target, AttackData attack = null)
    {
        GD.Print($"{Stats.CharacterName} attacks {target.Stats.CharacterName}!");
        _isAttacking = true; // mulai animasi

        if (attack != null)
        {
            _animator.PlayAttack(attack, target, () =>
            {
                if (target.IsDefending)
                {
                    target.OnParrySuccess();
                    GD.Print($"Parry! {target.Stats.CharacterName} blocked!");
                }
                else
                {
                    target.TakeDamage(attack.Damage);
                }
            }, () =>
            {
                // Callback saat animasi selesai penuh
                ATBCurrent = 0f;
                _isAttacking = false;
            });
        }
        else
        {
            if (target.IsDefending)
                target.OnParrySuccess();
            else
                target.TakeDamage(Stats.Attack);
            
            ATBCurrent = 0f;
            _isAttacking = false;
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