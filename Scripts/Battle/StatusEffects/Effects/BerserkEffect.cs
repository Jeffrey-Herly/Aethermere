using Godot;

[GlobalClass]
public partial class BerserkEffect : StatusEffect
{
    [Export] public float AttackMultiplier { get; set; } = 1.5f;

    // Berserk: ATB mengisi tidak stabil
    public override void ModifyATBSpeed(ref float speed)
    {
        // Random antara 0.5x - 2x speed
        speed *= (float)GD.RandRange(0.5, 2.0);
    }

    public override void ModifyAttack(ref float attack)
    {
        attack *= AttackMultiplier;
    }
}