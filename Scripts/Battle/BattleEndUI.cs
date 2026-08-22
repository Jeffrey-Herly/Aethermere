using Godot;

public partial class BattleEndUI : Control
{
    private BattleManager _battleManager;

    public void Initialize(BattleManager battleManager)
    {
        _battleManager = battleManager;
        _battleManager.BattleEnded += OnBattleEnded;
        Visible = false;
    }

    private void OnBattleEnded(bool playerWon)
    {
        Visible = true;
        SetAnchorsPreset(Control.LayoutPreset.FullRect); // tambah ini

        // Background gelap
        var bg = new ColorRect();
        bg.Color = new Color(0, 0, 0, 0.7f);
        bg.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(bg);

        // Label menang/kalah
        var label = new Label();
        label.Text = playerWon ? "VICTORY!" : "GAME OVER";
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        label.AddThemeFontSizeOverride("font_size", 64);
        label.Modulate = playerWon ? Colors.Yellow : Colors.Red;
        AddChild(label);

        // Tombol (kalau kalah)
        if (!playerWon)
        {
            var vbox = new VBoxContainer();
            vbox.SetAnchorsPreset(Control.LayoutPreset.Center);
            vbox.Position = new Vector2(-100, 50);
            AddChild(vbox);

            var btnMenu = new Button();
            btnMenu.Text = "Back to Menu";
            btnMenu.Pressed += () => GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");
            vbox.AddChild(btnMenu);

            var btnLoad = new Button();
            btnLoad.Text = "Last Save Point";
            btnLoad.Pressed += () => GD.Print("Load last save — TODO");
            vbox.AddChild(btnLoad);
        }

        // Stop semua proses battle
        GetTree().Paused = true;
        ProcessMode = ProcessModeEnum.Always;
    }
}