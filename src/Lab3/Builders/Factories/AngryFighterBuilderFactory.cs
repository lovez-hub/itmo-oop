namespace Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;

public sealed class AngryFighterBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder CreateBuilder()
    {
        return new AngryFighterBuilder();
    }
}