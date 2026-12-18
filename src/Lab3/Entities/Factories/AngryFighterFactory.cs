using Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Entities.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.Factories;

internal sealed class AngryFighterFactory : ICreatureFactory
{
    private readonly AngryFighterBuilderFactory _angryFighterBuilderFactory = new();

    public ICreature CreateCreature()
    {
        return _angryFighterBuilderFactory.CreateBuilder().Build();
    }
}