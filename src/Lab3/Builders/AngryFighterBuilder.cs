using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

internal sealed class AngryFighterBuilder : CreatureBuilderBase
{
    public AngryFighterBuilder() : base(6, 1) { }

    public override ICreature Build()
    {
        ICreature creature = AngryFighter.Create(Health, Damage);

        foreach (IApplyModifier modifier in Modifiers)
        {
            creature = modifier.ApplyModifer(creature);
        }

        return creature;
    }
}