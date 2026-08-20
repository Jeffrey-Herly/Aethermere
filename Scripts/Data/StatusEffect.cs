using Godot;

[GlobalClass]
public abstract partial class StatusEffect : Resource
{
    [Export] public string EffectName { get; set; } = "Unknown Effect";
    [Export] public float Duration { get; set; } = 3f;  // detik
    
    protected float _timeRemaining;
    protected CharacterStats _target;

    // Dipanggil saat efek pertama kali diaplikasikan ke karakter
    public virtual void OnApply(CharacterStats target)
    {
        _target = target;
        _timeRemaining = Duration;
    }

    // Dipanggil setiap frame selama efek aktif
    public virtual void OnTick(float delta)
    {
        _timeRemaining -= delta;
    }

    // Dipanggil saat efek berakhir
    public virtual void OnExpire()
    {
    }

    // Cek apakah efek sudah habis
    public bool IsExpired() => _timeRemaining <= 0f;

    // Dipanggil saat stat karakter dihitung — untuk modifikasi stat
    public virtual void ModifyATBSpeed(ref float speed) { }
    public virtual void ModifyDefense(ref float defense) { }
    public virtual void ModifyAttack(ref float attack) { }
}