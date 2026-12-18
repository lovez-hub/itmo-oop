using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services.Renders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services;

public class TreeOperations
{
    private readonly PathResolver _pathResolver;

    private readonly FileSystemEnumerator _enumerator;

    public TreeOperations(PathResolver pathResolver, FileSystemEnumerator enumerator)
    {
        _pathResolver = pathResolver;
        _enumerator = enumerator;
    }

    public OperationResult TreeGoTo(string path)
    {
        var inputPath = new FilePath(path);
        FilePath targetPath = _pathResolver.ResolveAbsolutePath(inputPath);

        if (!Directory.Exists(targetPath.Value))
        {
            return new OperationResult.Failure("Directory not found");
        }

        if (!_pathResolver.IsPathWithinConnection(targetPath))
        {
            return new OperationResult.Failure("Cannot go outside of a connection directory");
        }

        _pathResolver.UpdateLocalPath(targetPath);
        return new OperationResult.Success($"Successfully goto {targetPath.Value}");
    }

    public OperationResult TreeList(Depth depth, TreeRender render)
    {
        if (!_pathResolver.IsPathWithinConnection(_pathResolver.LocalPath))
            return new OperationResult.Failure("Directory outside connection or symbolic link");

        IReadOnlyList<FileSystemEntryBase> entries = _enumerator.EnumerateEntries(
            _pathResolver.LocalPath.Value,
            depth);

        string output = render.Render(entries);

        return new OperationResult.TreeDisplay(output);
    }
}