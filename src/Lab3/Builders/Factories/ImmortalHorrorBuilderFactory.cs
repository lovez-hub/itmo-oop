namespace Itmo.ObjectOrientedProgramming.Lab3.Builders.Factories;

public sealed class ImmortalHorrorBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder CreateBuilder()
    {
        return new ImmortalHorrorBuilder();
    }
}