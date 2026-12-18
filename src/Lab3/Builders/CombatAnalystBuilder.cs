using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

internal sealed class CombatAnalystBuilder : CreatureBuilderBase
{
    public CombatAnalystBuilder() : base(4, 2) { }

    public override ICreature Build()
    {
        ICreature creature = CombatAnalyst.Create(Health, Damage);

        foreach (IApplyModifier modifier in Modifiers)
        {
            creature = modifier.ApplyModifer(creature);
        }

        return creature;
    }
}