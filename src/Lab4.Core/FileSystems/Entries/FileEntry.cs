namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;

public class FileEntry : FileSystemEntryBase
{
    public FileEntry(string path, string fileName) : base(path, fileName) { }

    public long Size { get; init; }
}