using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

public class MasterOfAmulets : Creature
{
    private const int DefaultHealth = 2;

    private const int DefaultDamage = 5;

    private MasterOfAmulets(int health = DefaultHealth, int damage = DefaultDamage)
        : base(
            new Health(health),
            new Attack(damage))
    { }

    public static ICreature Create(int health, int damage) => new MasterOfAmulets(health, damage);

    protected MasterOfAmulets(MasterOfAmulets other) : base(other) { }

    public override ICreature Clone()
    {
        return new MasterOfAmulets(this);
    }
}