namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;

public class DirectoryEntry : FileSystemEntryBase
{
    private readonly Func<IEnumerable<FileSystemEntryBase>> _childrenLoader;

    public DirectoryEntry(
        string path,
        string fileName,
        Func<IEnumerable<FileSystemEntryBase>> childrenLoader) : base(path, fileName)
    {
        _childrenLoader = childrenLoader;
    }

    public IEnumerable<FileSystemEntryBase> GetChildren()
    {
        return _childrenLoader();
    }
}