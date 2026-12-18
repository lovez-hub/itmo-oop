using Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;

internal sealed class MasterOfAmuletsFactory : ICreatureFactory
{
    private readonly MasterOfAmuletsBuilderFactory _amuletsBuilderFactory = new();

    public ICreature CreateCreature()
    {
        return _amuletsBuilderFactory.CreateBuilder().Build();
    }
}