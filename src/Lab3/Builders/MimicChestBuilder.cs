using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

internal sealed class MimicChestBuilder : CreatureBuilderBase
{
    public MimicChestBuilder() : base(1, 1) { }

    public override ICreature Build()
    {
        ICreature chest = MimicChest.Create(Health, Damage);

        foreach (IApplyModifier modifier in Modifiers)
        {
            chest = modifier.ApplyModifer(chest);
        }

        return chest;
    }
}