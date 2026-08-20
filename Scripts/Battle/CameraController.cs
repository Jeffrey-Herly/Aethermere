using Godot;

public partial class CameraController : Node3D
{
    [Export] public float TiltStrength { get; set; } = 5f;   // seberapa jauh menoleh
    [Export] public float SmoothSpeed { get; set; } = 3f;    // kelembutan gerakan

    private Vector3 _defaultRotation;
    private Camera3D _camera;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("Camera3D");
        _defaultRotation = _camera.RotationDegrees;
    }

    public override void _Process(double delta)
    {
        Vector2 screenSize = GetViewport().GetVisibleRect().Size;
        Vector2 mousePos = GetViewport().GetMousePosition();

        // Normalkan posisi mouse (-1 sampai 1)
        float normalX = (mousePos.X / screenSize.X - 0.5f) * 2f;
        float normalY = (mousePos.Y / screenSize.Y - 0.5f) * 2f;

        // Target rotation
        Vector3 targetRotation = new Vector3(
            _defaultRotation.X + (-normalY * TiltStrength),
            _defaultRotation.Y + (normalX * TiltStrength),
            _defaultRotation.Z
        );

        // Smooth lerp ke target
        _camera.RotationDegrees = _camera.RotationDegrees.Lerp(
            targetRotation,
            SmoothSpeed * (float)delta
        );
    }
}