using Godot;

[GlobalClass]
public partial class SlowEffect : StatusEffect
{
    [Export] public float SpeedMultiplier { get; set; } = 0.5f;

    public override void ModifyATBSpeed(ref float speed)
    {
        speed *= SpeedMultiplier;
    }
}