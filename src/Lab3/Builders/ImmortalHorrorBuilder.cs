using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

internal sealed class ImmortalHorrorBuilder : CreatureBuilderBase
{
    public ImmortalHorrorBuilder() : base(4, 4) { }

    public override ICreature Build()
    {
        ICreature creature = ImmortalHorror.Create(Health, Damage);

        foreach (IApplyModifier modifier in Modifiers)
        {
            creature = modifier.ApplyModifer(creature);
        }

        return creature;
    }
}