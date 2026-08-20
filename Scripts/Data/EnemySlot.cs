using Godot;

[GlobalClass]
public partial class EnemySlot : Resource
{
    [Export] public float PosX { get; set; } = 0f;
    [Export] public float PosY { get; set; } = 1f;  // tinggi
    [Export] public float PosZ { get; set; } = -3f; // kedalaman
    [Export] public CharacterStats EnemyStats { get; set; }
    [Export] public bool IsReserve { get; set; } = false; // true = cadangan
}