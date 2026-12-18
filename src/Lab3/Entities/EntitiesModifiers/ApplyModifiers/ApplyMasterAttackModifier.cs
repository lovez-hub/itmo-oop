using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;

public class ApplyMasterAttackModifier : IApplyModifier
{
    public ICreature ApplyModifer(ICreature creature)
    {
        return new MasterAttackModifer(creature);
    }
}