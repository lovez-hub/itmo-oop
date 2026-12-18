namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods.ModsType;

public class LocalMode : IMode
{
    public string Connect(string path)
    {
        return path;
    }

    public string FileShow(string path)
    {
        return File.ReadAllText(path);
    }
}