using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods.ModsType;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;

public class DefaultModeFactory : IModeFactory
{
    public IMode CreateMode(string mode)
    {
        return mode switch
        {
            "local" => new LocalMode(),
            _ => throw new ArgumentException("Unknown mode: " + mode),
        };
    }
}