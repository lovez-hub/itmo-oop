namespace Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;

public sealed class CombatAnalystBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder CreateBuilder()
    {
        return new CombatAnalystBuilder();
    }
}