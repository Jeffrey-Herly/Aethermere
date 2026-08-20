using Godot;

[GlobalClass]
public partial class HasteEffect : StatusEffect
{
    [Export] public float SpeedMultiplier { get; set; } = 1.5f;

    public override void ModifyATBSpeed(ref float speed)
    {
        speed *= SpeedMultiplier;
    }
}