using Godot;

[GlobalClass]
public partial class BerserkEffect : StatusEffect
{
    [Export] public float AttackMultiplier { get; set; } = 1.5f;

    public override void ModifyATBSpeed(ref float speed)
    {
        speed *= (float)GD.RandRange(0.5, 2.0);
    }

    public override void ModifyAttack(ref float attack)
    {
        attack *= AttackMultiplier;
    }
}