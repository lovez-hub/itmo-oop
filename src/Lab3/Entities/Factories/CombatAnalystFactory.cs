using Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;

internal sealed class CombatAnalystFactory : ICreatureFactory
{
    private readonly CombatAnalystBuilderFactory _analystBuilderFactory = new();

    public ICreature CreateCreature()
    {
        return _analystBuilderFactory.CreateBuilder().Build();
    }
}