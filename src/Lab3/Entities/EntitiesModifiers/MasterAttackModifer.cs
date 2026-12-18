using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers;

public class MasterAttackModifer : CreatureModifer
{
    public MasterAttackModifer(ICreature creature) : base(creature) { }

    public override void Attack(ICreature creature)
    {
        Creature.Attack(creature);
        if (creature.Health > 0)
        {
            Creature.Attack(creature);
        }
    }

    public override ICreature Clone()
    {
        return new MasterAttackModifer(Creature.Clone());
    }
}