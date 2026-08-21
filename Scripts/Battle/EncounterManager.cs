using Godot;
using System.Collections.Generic;

public partial class EncounterManager : Node
{
    [Export] public BattleEncounter Encounter { get; set; }
    
    private BattleManager _battleManager;
    private List<EnemySlot> _reserveQueue = new List<EnemySlot>();
    private Dictionary<int, EnemyBattle> _activeSlots = new Dictionary<int, EnemyBattle>();

    public void Initialize(BattleManager battleManager)
    {
        _battleManager = battleManager;
    }

    public void SetupEncounter()
    {
        if (Encounter == null) return;

        // Isi reserve queue
        GD.Print($"Active slots: {Encounter.ActiveSlots.Count}, Reserve slots: {Encounter.ReserveSlots.Count}");

        foreach (var slot in Encounter.ReserveSlots)
        {
            GD.Print($"Reserve slot: {slot?.EnemyStats?.CharacterName ?? "NULL slot"}");
            _reserveQueue.Add(slot);
        }

        GD.Print($"Reserve queue size: {_reserveQueue.Count}");
        
        // Spawn musuh aktif
        var slots = new List<EnemySlot>();
        foreach (var slot in Encounter.ActiveSlots)
            slots.Add(slot);

        // Kalau tidak prefixed → random posisi
        if (!Encounter.IsPrefixed)
            slots = ShuffleSlots(slots);

        for (int i = 0; i < slots.Count; i++)
        {
            var slot = slots[i];
            GD.Print($"Slot {i}: EnemyStats = {(slot.EnemyStats != null ? slot.EnemyStats.CharacterName : "NULL")}");
            if (slot.EnemyStats == null) continue;
            SpawnEnemy(slot, i);
        }    }

private void SpawnEnemy(EnemySlot slot, int slotIndex)
{
    var enemy = new EnemyBattle();
    enemy.Stats = slot.EnemyStats.Duplicate() as CharacterStats;
    enemy.Position = new Vector3(slot.PosX, slot.PosY, slot.PosZ);

    var mesh = new MeshInstance3D();
    mesh.Mesh = new BoxMesh();
    enemy.AddChild(mesh);

    GetParent().AddChild(enemy);
    
    // Subscribe ke event mati
    enemy.EnemyDied += (deadEnemy) => OnEnemyDied(slotIndex, slot);
    
    enemy.Initialize(_battleManager.GetPlayerParty(), _battleManager);
    _battleManager.RegisterEnemy(enemy);
    _activeSlots[slotIndex] = enemy;

    GD.Print($"Spawned {slot.EnemyStats.CharacterName} at slot {slotIndex}, GlobalPos: {enemy.GlobalPosition}");
}

    public void OnEnemyDied(int slotIndex, EnemySlot deadSlot)
    {
        _battleManager.GetEnemies().Remove(_activeSlots[slotIndex]);
        _activeSlots.Remove(slotIndex);
        
        if (_reserveQueue.Count == 0)
        {
            GD.Print("No more reserves!");
            return;
        }

        var nextEnemy = _reserveQueue[0];
        _reserveQueue.RemoveAt(0);
        
        // Gunakan posisi slot yang kosong, bukan posisi reserve
        nextEnemy.PosX = deadSlot.PosX;
        nextEnemy.PosY = deadSlot.PosY;
        nextEnemy.PosZ = deadSlot.PosZ;
        
        GD.Print($"Reserve {nextEnemy.EnemyStats.CharacterName} entering at slot {slotIndex}!");
        SpawnEnemy(nextEnemy, slotIndex);
    }
    private List<EnemySlot> ShuffleSlots(List<EnemySlot> slots)
    {
        var result = new List<EnemySlot>(slots);
        for (int i = result.Count - 1; i > 0; i--)
        {
            int j = (int)GD.RandRange(0, i + 1);
            (result[i], result[j]) = (result[j], result[i]);
        }
        return result;
    }
}