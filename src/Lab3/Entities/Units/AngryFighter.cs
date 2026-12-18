using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

public class AngryFighter : Creature
{
    private const int DefaultHealth = 6;

    private const int DefaultDamage = 1;

    private AngryFighter(int health = DefaultHealth, int damage = DefaultDamage)
        : base(
            new Health(health),
            new Attack(damage))
    { }

    private AngryFighter(AngryFighter other) : base(other) { }

    public static ICreature Create(int health, int damage) => new AngryFighter(health, damage);

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        if (Health > 0)
        {
            Damage *= 2;
        }
    }

    public override ICreature Clone()
    {
        return new AngryFighter(this);
    }
}