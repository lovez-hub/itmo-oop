using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

public class CombatAnalyst : Creature
{
    private const int DefaultHealth = 4;

    private const int DefaultDamage = 2;

    private const int AttackBonus = 2;

    protected CombatAnalyst(CombatAnalyst other) : base(other) { }

    private CombatAnalyst(int health = DefaultHealth, int damage = DefaultDamage)
        : base(
            new Health(health),
            new Attack(damage))
    { }

    public static ICreature Create(int health, int damage) => new CombatAnalyst(health, damage);

    public override void Attack(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature);

        if (!Damage.IsPositive || !Health.IsPositive)
        {
            return;
        }

        Attack boostedDamage = Damage + AttackBonus;
        creature.TakeDamage(boostedDamage.Value);
    }

    public override ICreature Clone()
    {
        return new CombatAnalyst(this);
    }
}