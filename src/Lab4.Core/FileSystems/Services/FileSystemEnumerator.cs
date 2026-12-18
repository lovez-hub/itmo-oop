using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services;

public class FileSystemEnumerator
{
    public IReadOnlyList<FileSystemEntryBase> EnumerateEntries(string path, Depth depth)
    {
        var entries = new List<FileSystemEntryBase>();

        if (depth.Value <= 0)
        {
            return entries;
        }

        foreach (string dir in Directory.EnumerateDirectories(path))
        {
            string dirName = Path.GetFileName(dir);
            entries.Add(new DirectoryEntry(
                dir,
                dirName,
                () => EnumerateEntries(dir, depth - 1)));
        }

        foreach (string file in Directory.EnumerateFiles(path))
        {
            entries.Add(new FileEntry(file, Path.GetFileName(file)));
        }

        return entries;
    }
}