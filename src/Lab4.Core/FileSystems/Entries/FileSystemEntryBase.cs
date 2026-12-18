namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;

public abstract class FileSystemEntryBase
{
    public string Name { get; }

    public string Path { get; }

    protected FileSystemEntryBase(string path, string fileName)
    {
        Name = fileName ?? throw new ArgumentNullException(nameof(fileName));
        Path = path ?? throw new ArgumentNullException(nameof(path));
    }
}