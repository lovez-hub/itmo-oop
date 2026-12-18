namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;

public interface IModeFactory
{
    IMode CreateMode(string mode);
}