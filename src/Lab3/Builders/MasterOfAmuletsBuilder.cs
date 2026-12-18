using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers.ApplyModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Builders;

internal sealed class MasterOfAmuletsBuilder : CreatureBuilderBase
{
    public MasterOfAmuletsBuilder() : base(2, 5) { }

    public override ICreature Build()
    {
        ICreature masterOfAmulets = MasterOfAmulets.Create(Health, Damage);
        masterOfAmulets = new MagicShieldModifer(masterOfAmulets);
        masterOfAmulets = new MasterAttackModifer(masterOfAmulets);

        foreach (IApplyModifier modifier in Modifiers)
        {
            masterOfAmulets = modifier.ApplyModifer(masterOfAmulets);
        }

        return masterOfAmulets;
    }
}