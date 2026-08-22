using Godot;
using Godot.Collections;

[GlobalClass]
public partial class AttackData : Resource
{
    public enum AttackType { Melee, Ranged }

    [Export] public string AttackName { get; set; } = "Basic Attack";
    [Export] public AttackType Type { get; set; } = AttackType.Melee;
    [Export] public int Damage { get; set; } = 10;

    // Melee
    [Export] public float WindupDuration { get; set; } = 0.5f;  // durasi alert sebelum bergerak
    [Export] public float MoveSpeed { get; set; } = 5f;          // kecepatan mendekati target
    [Export] public float TimeAtTarget { get; set; } = 0.3f;     // lama di depan target
    [Export] public float HitDelay { get; set; } = 0f;           // delay damage setelah tiba (0 = mendarat saat tiba)
    [Export] public float ReturnSpeed { get; set; } = 8f;        // kecepatan kembali ke posisi

    // Ranged
    [Export] public float ProjectileSpeed { get; set; } = 10f;   // kecepatan proyektil
    [Export] public float ProjectileWindup { get; set; } = 0.3f; // animasi pembuka ranged
}