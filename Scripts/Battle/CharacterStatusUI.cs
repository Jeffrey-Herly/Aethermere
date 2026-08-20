using Godot;

public partial class CharacterStatusUI : Control
{
    private CharacterBattle _character;
    private Camera3D _camera;
    private ProgressBar _hpBar;
    private ProgressBar _mpBar;
    private ProgressBar _atbBar;

    public void Initialize(CharacterBattle character, Camera3D camera)
    {
        _character = character;
        _camera = camera;

        // Layout vertikal, bar kecil
        var vbox = new VBoxContainer();
        vbox.AddThemeConstantOverride("separation", 2);
        AddChild(vbox);

        // HP bar — merah
        _hpBar = CreateBar(80, 6, new Color(0.8f, 0.1f, 0.1f));
        vbox.AddChild(_hpBar);

        // MP bar — biru
        _mpBar = CreateBar(80, 6, new Color(0.1f, 0.3f, 0.9f));
        vbox.AddChild(_mpBar);

        // ATB bar — putih abu-abu
        _atbBar = CreateBar(80, 6, new Color(0.7f, 0.7f, 0.7f));
        vbox.AddChild(_atbBar);

        // Set max values
        _hpBar.MaxValue = character.Stats.MaxHP;
        _mpBar.MaxValue = character.Stats.MaxMP;
        _atbBar.MaxValue = character.Stats.ATBMax;
    }

    private ProgressBar CreateBar(float width, float height, Color color)
    {
        var bar = new ProgressBar();
        bar.CustomMinimumSize = new Vector2(width, height);
        bar.ShowPercentage = false;
        bar.Modulate = color;
        return bar;
    }

    public override void _Process(double delta)
    {
        if (_character == null || _camera == null) return;

        // Update nilai bar
        _hpBar.Value = _character.Stats.CurrentHP;
        _mpBar.Value = _character.Stats.CurrentMP;
        _atbBar.Value = _character.ATBCurrent;

        // ATB full → putih terang
        _atbBar.Modulate = _character.IsATBFull
            ? Colors.White
            : new Color(0.7f, 0.7f, 0.7f);

        // Defend → ATB bar cyan
        if (_character.IsDefending)
            _atbBar.Modulate = Colors.Cyan;

        // Posisikan UI di bawah karakter di layar
        Vector3 worldPos = _character.GlobalPosition + new Vector3(0, -0.5f, 0);
        Vector2 screenPos = _camera.UnprojectPosition(worldPos);
        Position = screenPos - new Vector2(40, 0); // center bar
    }
}