using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;

public interface ICreatureFactory
{
    ICreature CreateCreature();
}