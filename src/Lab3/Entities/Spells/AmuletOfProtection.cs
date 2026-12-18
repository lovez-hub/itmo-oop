using Itmo.ObjectOrientedProgramming.Lab3.Entities.EntitiesModifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;

public class AmuletOfProtection : ISpell
{
    public AmuletOfProtection(SpellCreationKey key)
    {
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key), "Spells can only be created through game Board");
        }
    }

    public ICreature ApplySpell(ICreature creature)
    {
        ArgumentNullException.ThrowIfNull(creature);

        return new MagicShieldModifer(creature);
    }
}