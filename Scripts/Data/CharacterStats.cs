using Godot;

[GlobalClass]
public partial class CharacterStats : Resource
{
    [Export] public string CharacterName { get; set; } = "Unknown";
    [Export] public int MaxHP { get; set; } = 100;
    [Export] public int CurrentHP { get; set; } = 100;
	[Export] public int MaxMP { get; set; } = 50;
	[Export] public int CurrentMP { get; set; } = 50;
    [Export] public int Attack { get; set; } = 10;
    [Export] public int Defense { get; set; } = 5;
    [Export] public int Speed { get; set; } = 10;
    [Export] public int MagicAttack { get; set; } = 10;
    [Export] public int MagicDefense { get; set; } = 5;
    [Export] public float ATBMax { get; set; } = 100f;

    // Tambah di dalam class CharacterStats
    [Export] public Godot.Collections.Array<AttackData> Attacks { get; set; } = new Godot.Collections.Array<AttackData>();
}