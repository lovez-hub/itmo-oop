using Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;

internal sealed class MimicChestFactory : ICreatureFactory
{
    private readonly MimicChestBuilderFactory _mimicChestBuilderFactory = new();

    public ICreature CreateCreature()
    {
        return _mimicChestBuilderFactory.CreateBuilder().Build();
    }
}