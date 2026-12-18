using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;

public class MagicMirror : ISpell
{
    public MagicMirror(SpellCreationKey key)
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
        {
            c.SwapHealthAndDamage();
        }

        return creature;
    }
}