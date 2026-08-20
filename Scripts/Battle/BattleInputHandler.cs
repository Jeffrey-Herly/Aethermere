using Godot;

public partial class BattleInputHandler : Node
{
    private BattleManager _battleManager;

    public override void _Ready()
    {
        // Cari BattleManager di parent
        _battleManager = GetParent<BattleManager>();
        if (_battleManager == null)
            GD.PrintErr("BattleInputHandler: BattleManager not found!");
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
        {
            switch (keyEvent.Keycode)
            {
                case Key.Key1:
                    GD.Print("Defend input: slot 1");
                    _battleManager?.ExecuteDefend(1);
                    break;
                case Key.Key2:
                    GD.Print("Defend input: slot 2");
                    _battleManager?.ExecuteDefend(2);
                    break;
                case Key.Key3:
                    GD.Print("Defend input: slot 3");
                    _battleManager?.ExecuteDefend(3);
                    break;
                case Key.Key4:
                    GD.Print("Defend input: slot 4");
                    _battleManager?.ExecuteDefend(4);
                    break;
            }
        }
    }
}