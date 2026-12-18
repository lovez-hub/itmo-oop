using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services;

public class PathResolver
{
    public FilePath LocalPath { get; private set; }

    private readonly FilePath _connectionPath;

    public PathResolver(FilePath connectionPath, FilePath localPath)
    {
        _connectionPath = connectionPath;
        LocalPath = localPath;
    }

    public void UpdateLocalPath(FilePath newPath)
    {
        LocalPath = newPath;
    }

    public FilePath ResolveAbsolutePath(FilePath path)
    {
        if (path.Value.StartsWith('/'))
        {
            return ResolveFromConnectionRoot(path);
        }

        return ResolveFromLocalPath(path);
    }

    public FilePath ResolveFinalDestination(FilePath sourcePath, FilePath destPath)
    {
        if (Directory.Exists(destPath.Value))
        {
            string fileName = Path.GetFileName(sourcePath.Value);
            return new FilePath(Path.Combine(destPath.Value, fileName));
        }

        return destPath;
    }

    public bool IsPathWithinConnection(FilePath path)
    {
        string root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(_connectionPath.Value));
        string target = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path.Value));
        StringComparison comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        while (!string.Equals(root, target, comparison))
        {
            string? parent = Path.GetDirectoryName(target);
            if (parent is null || new FileInfo(target).LinkTarget is not null)
                return false;

            target = parent;
        }

        return true;
    }

    private FilePath ResolveFromLocalPath(FilePath path)
    {
        string combinedPath = Path.Combine(LocalPath.Value, path.Value);
        return new FilePath(Path.GetFullPath(combinedPath));
    }

    private FilePath ResolveFromConnectionRoot(FilePath path)
    {
        string combinedPath = Path.Combine(_connectionPath.Value, path.Value.TrimStart('/'));
        return new FilePath(Path.GetFullPath(combinedPath));
    }
}