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
        foreach (var slot in Encounter.ReserveSlots)
            _reserveQueue.Add(slot);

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
            if (slot.EnemyStats == null) continue;
            SpawnEnemy(slot, i);
        }
    }

    private void SpawnEnemy(EnemySlot slot, int slotIndex)
    {
        var enemy = new EnemyBattle();
        enemy.Stats = slot.EnemyStats.Duplicate() as CharacterStats;
        enemy.Position = new Vector3(slot.PosX, slot.PosY, slot.PosZ);

        // Tambah mesh placeholder
        var mesh = new MeshInstance3D();
        mesh.Mesh = new BoxMesh();
        enemy.AddChild(mesh);

        GetParent().AddChild(enemy);
        enemy.Initialize(_battleManager.GetPlayerParty(), _battleManager);
        _battleManager.RegisterEnemy(enemy);
        _activeSlots[slotIndex] = enemy;

        GD.Print($"Spawned {slot.EnemyStats.CharacterName} at slot {slotIndex}");
    }

    // Dipanggil saat musuh mati — cek apakah ada reserve
    public void OnEnemyDied(int slotIndex)
    {
        if (_reserveQueue.Count == 0) return;

        var nextEnemy = _reserveQueue[0];
        _reserveQueue.RemoveAt(0);

        GD.Print($"Reserve {nextEnemy.EnemyStats.CharacterName} entering battle!");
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