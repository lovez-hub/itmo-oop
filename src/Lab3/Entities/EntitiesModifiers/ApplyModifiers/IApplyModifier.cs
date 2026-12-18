using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;

public interface IApplyModifier
{
    ICreature ApplyModifer(ICreature creature);
}