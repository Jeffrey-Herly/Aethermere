using Godot;
using Godot.Collections;

[GlobalClass]
public partial class BattleEncounter : Resource
{
    [Export] public string EncounterName { get; set; } = "Unknown Encounter";
    
    // Slot aktif — max 5, posisi sudah ditentukan
    [Export] public Array<EnemySlot> ActiveSlots { get; set; } = new Array<EnemySlot>();
    
    // Reserve — antri masuk saat slot kosong
    [Export] public Array<EnemySlot> ReserveSlots { get; set; } = new Array<EnemySlot>();
    
    // Kalau false → posisi di-random dari ActiveSlots yang tersedia
    [Export] public bool IsPrefixed { get; set; } = false;
}