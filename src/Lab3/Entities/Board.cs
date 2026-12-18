using Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Spells.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities;

public class Board : IBoard, IPrototype<Board>
{
    private const int MaxCreatureCount = 7;

    private readonly List<ICreature> _creatures = new();

    public ISpellFactory Spells { get; }

    public Board()
    {
        Spells = new SpellFactory(new SpellCreationKey());
    }

    public void AddCreature(ICreature creature)
    {
        if (_creatures.Count >= MaxCreatureCount)
        {
            throw new InvalidOperationException("Too many creatures - max 7 creatures");
        }

        _creatures.Add(creature.Clone());
    }

    public void ApplySpell(ISpell spell, int id)
    {
        ArgumentNullException.ThrowIfNull(spell);
        if (id < 0 || id >= _creatures.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        _creatures[id] = spell.ApplySpell(_creatures[id]);
    }

    public ICreature GetCreature(int id)
    {
        return _creatures[id];
    }

    public IReadOnlyCollection<ICreature> GetAllCreatures()
    {
        return _creatures.AsReadOnly();
    }

    public ICreature? GetAttacker()
    {
        return _creatures.FirstOrDefault(c => c.CanAttack());
    }

    public ICreature? GetDefender()
    {
        return _creatures.FirstOrDefault(c => c.CanDefend());
    }

    public Board Clone()
    {
        var cloneBoard = new Board();
        foreach (ICreature creature in _creatures)
        {
            cloneBoard.AddCreature(creature.Clone());
        }

        return cloneBoard;
    }
}