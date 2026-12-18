using Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities;

public interface IBoard
{
    void AddCreature(ICreature creature);

    ICreature GetCreature(int id);

    void ApplySpell(ISpell spell, int id);

    IReadOnlyCollection<ICreature> GetAllCreatures();

    ICreature? GetAttacker();

    ICreature? GetDefender();
}