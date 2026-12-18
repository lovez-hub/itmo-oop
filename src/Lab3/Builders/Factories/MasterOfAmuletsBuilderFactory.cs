namespace Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;

public sealed class MasterOfAmuletsBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder CreateBuilder()
    {
        return new MasterOfAmuletsBuilder();
    }
}