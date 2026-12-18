using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;

public class EndurancePotion : ISpell
{
    private const int HealthBonus = 5;

    public EndurancePotion(SpellCreationKey key)
    {
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key), "Spells can only be created through game Board");
        }
    }

    public ICreature ApplySpell(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature);
        if (creature is Creature c)
            c.IncreaseHealth(HealthBonus);

        return creature;
    }
}