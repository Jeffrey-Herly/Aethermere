using Godot;

public partial class CharacterBattle : Node3D
{
    [Export] public CharacterStats Stats { get; set; }

    // ATB
    public float ATBCurrent { get; private set; } = 0f;
    public bool IsATBFull => ATBCurrent >= Stats.ATBMax;

    // Defend
    public bool IsDefending { get; private set; } = false;
    private float _defendDuration = 1f;
    private float _defendTimer = 0f;
    private float _defendCooldown = 3f;
    private float _defendCooldownTimer = 0f;
    public bool CanDefend => _defendCooldownTimer <= 0f && !IsDefending;

    // Status
    public bool IsBerserk { get; private set; } = false;
    public bool IsAlive => Stats.CurrentHP > 0;

    // Position slot (1-4)
    [Export] public int PositionSlot { get; set; } = 1;
    // Status effect manager
    private StatusEffectManager _statusManager;

    // Signal saat ATB penuh
    [Signal] public delegate void ATBFullEventHandler(CharacterBattle character);

    public override void _Ready()
    {
        _statusManager = new StatusEffectManager();
        AddChild(_statusManager);
    }

    public override void _Process(double delta)
    {
        if (!IsAlive) return;

        float dt = (float)delta;

        // Update cooldown defend
        if (_defendCooldownTimer > 0f)
            _defendCooldownTimer -= dt;

        // Update durasi defend
        if (IsDefending)
        {
            _defendTimer -= dt;
            if (_defendTimer <= 0f)
                StopDefend();
            return; // ATB tidak mengisi saat defend
        }

        // Tick status effects
        _statusManager.Tick(dt);

        // Hitung ATB speed dengan status effect
        float atbSpeed = Stats.Speed;
        _statusManager.ModifyATBSpeed(ref atbSpeed);

        // Berserk: ATB tidak stabil
        if (IsBerserk)
            atbSpeed *= (float)GD.RandRange(0.5, 2.0);

        // Isi ATB
        if (!IsATBFull)
        {
            ATBCurrent += atbSpeed * dt;
            if (ATBCurrent >= Stats.ATBMax)
            {
                ATBCurrent = Stats.ATBMax;
                GD.Print($"{Stats.CharacterName} ATB Full!");
                EmitSignal(SignalName.ATBFull, this);
            }
        }
    }

    public void StartDefend()
    {
        if (!CanDefend || IsBerserk) return;
        IsDefending = true;
        _defendTimer = _defendDuration;
        _defendCooldownTimer = _defendCooldown;
        GD.Print($"{Stats.CharacterName} is Defending!");
    }

    public void StopDefend()
    {
        IsDefending = false;
        _defendTimer = 0f;
    }

    public void OnParrySuccess()
    {
        StopDefend();           // defend langsung berhenti
        _defendCooldownTimer = 0f;  // cooldown reset ke 0
        // ATB otomatis jalan karena IsDefending sudah false
        GD.Print($"{Stats.CharacterName} Parry Success!");
    }

    public void TakeDamage(int rawDamage)
    {
        float defense = Stats.Defense;
        _statusManager.ModifyDefense(ref defense);

        int finalDamage = rawDamage;
        if (IsDefending)
            finalDamage = Mathf.Max(1, rawDamage - (int)defense);

        Stats.CurrentHP = Mathf.Max(0, Stats.CurrentHP - finalDamage);
    }

    public void ConsumeATB(float amount = -1)
    {
        ATBCurrent = amount < 0 ? 0f : Mathf.Max(0f, ATBCurrent - amount);
    }

    public void AddStatusEffect(StatusEffect effect)
    {
        _statusManager.AddEffect(effect, Stats);
        if (effect is BerserkEffect)
            IsBerserk = true;
    }

    public void RemoveStatusEffect<T>() where T : StatusEffect
    {
        _statusManager.RemoveEffect<T>();
        if (typeof(T) == typeof(BerserkEffect))
            IsBerserk = false;
    }
}