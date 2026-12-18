namespace Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;

public sealed class MimicChestBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder CreateBuilder()
    {
        return new MimicChestBuilder();
    }
}