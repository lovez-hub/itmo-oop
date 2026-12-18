using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

public class MimicChest : Creature
{
    private const int DefaultHealth = 1;

    private const int DefaultDamage = 1;

    private MimicChest(int health = DefaultHealth, int damage = DefaultDamage)
        : base(
            new Health(health),
            new Attack(damage))
    { }

    public static ICreature Create(int health, int damage) => new MimicChest(health, damage);

    private MimicChest(MimicChest other) : base(other) { }

    public override void Attack(ICreature creature)
    {
        Health = new Health(Math.Max(Health.Value, creature.Health.Value));
        Damage = new Attack(Math.Max(Damage.Value, creature.Damage.Value));

        base.Attack(creature);
    }

    public override ICreature Clone()
    {
        return new MimicChest(this);
    }
}