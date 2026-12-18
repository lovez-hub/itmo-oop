using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

public interface ICreatureBuilder
{
    ICreatureBuilder WithHealth(int health);

    ICreatureBuilder WithDamage(int damage);

    ICreatureBuilder WithModifier(IApplyModifier modifier);

    ICreature Build();
}