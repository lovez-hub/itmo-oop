using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;

public interface ISpell
{
    ICreature ApplySpell(ICreature creature);
}