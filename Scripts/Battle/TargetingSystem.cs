using Godot;
using System;
using System.Collections.Generic;

public partial class TargetingSystem : Node
{
    private BattleManager _battleManager;
    private Camera3D _camera;
    private Action<Node3D> _onTargetSelected;
    private Action _onCancelled;
    private List<Node3D> _validTargets = new List<Node3D>();
    public bool IsSelecting { get; private set; } = false;

    public void Initialize(BattleManager battleManager, Camera3D camera)
    {
        _battleManager = battleManager;
        _camera = camera;
    }

    public void StartTargeting(List<Node3D> targets, Action<Node3D> onSelected, Action onCancelled = null)
    {
        _validTargets = targets;
        _onTargetSelected = onSelected;
        _onCancelled = onCancelled;
        IsSelecting = true;
        GD.Print("Targeting mode ON");
    }

    public void CancelTargeting()
    {
        if (!IsSelecting) return; // Cegah infinite loop
        IsSelecting = false;
        _validTargets.Clear();
        var callback = _onCancelled;
        _onTargetSelected = null;
        _onCancelled = null;
        callback?.Invoke();
        GD.Print("Targeting cancelled");
    }

    public override void _Input(InputEvent @event)
    {
        if (!IsSelecting) return;
        if (@event is not InputEventMouseButton mouse) return;
        if (!mouse.Pressed || mouse.ButtonIndex != MouseButton.Left) return;

        Vector2 mousePos = GetViewport().GetMousePosition();
        GD.Print($"Mouse clicked at: {mousePos}");

        // Cek setiap target berdasarkan posisi layar
        foreach (Node3D target in _validTargets)
        {
            // Konversi posisi 3D target ke posisi 2D layar
            Vector2 screenPos = _camera.UnprojectPosition(target.GlobalPosition);
            GD.Print($"{target.Name} GlobalPos: {target.GlobalPosition} → ScreenPos: {screenPos}");

            float distance = mousePos.DistanceTo(screenPos);

            GD.Print($"Target {target.Name} screen pos: {screenPos}, distance: {distance}");

            // Kalau klik dalam radius 80px dari center target
            if (distance < 150f)
            {
                GD.Print($"Target selected: {target.Name}");
                _onTargetSelected?.Invoke(target);
                IsSelecting = false;
                _validTargets.Clear();
                return;
            }
        }

        // Klik tidak kena target → cancel
        GD.Print("No target hit, cancelling");
        CancelTargeting();
    }
}