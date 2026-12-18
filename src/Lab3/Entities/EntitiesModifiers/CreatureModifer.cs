using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers;

public abstract class CreatureModifer : ICreature
{
    public Health Health => Creature.Health;

    public Attack Damage => Creature.Damage;

    protected ICreature Creature { get; }

    protected CreatureModifer(ICreature creature)
    {
        Creature = creature;
    }

    public virtual void TakeDamage(int amount)
    {
        Creature.TakeDamage(amount);
    }

    public virtual void Attack(ICreature creature)
    {
        Creature.Attack(creature);
    }

    public bool CanAttack()
    {
        return Health > 0 && Damage > 0;
    }

    public bool CanDefend()
    {
        return Health > 0;
    }

    public abstract ICreature Clone();
}