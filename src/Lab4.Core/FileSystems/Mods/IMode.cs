namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;

public interface IMode
{
    string Connect(string path);

    string FileShow(string path);
}