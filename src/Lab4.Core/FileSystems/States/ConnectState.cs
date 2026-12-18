using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services.Renders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.States;

public class ConnectState : IFileSystemState
{
    private readonly PathResolver _pathResolver;

    private readonly FileSystemEnumerator _enumerator;

    private readonly FileOperations _fileOperations;

    private readonly TreeOperations _treeOperations;

    public ConnectState(FilePath connectionPath, FilePath localPath)
    {
        _pathResolver = new PathResolver(connectionPath, localPath);
        _enumerator = new FileSystemEnumerator();
        _fileOperations = new FileOperations(_pathResolver);
        _treeOperations = new TreeOperations(_pathResolver, _enumerator);
    }

    public OperationResult Connect(FileSystem fileSystem, string path, IMode mode)
    {
        return new OperationResult.Failure("Already connected to a file system");
    }

    public OperationResult Disconnect(FileSystem fileSystem)
    {
        fileSystem.UpdateState(new DisconnectState());
        return new OperationResult.Success("Successfully disconnected");
    }

    public OperationResult TreeGoTo(string path)
    {
        return _treeOperations.TreeGoTo(path);
    }

    public OperationResult TreeList(Depth depth, TreeRender render)
    {
        return _treeOperations.TreeList(depth, render);
    }

    public OperationResult FileShow(string path, IMode mode)
    {
        return _fileOperations.Show(path, mode);
    }

    public OperationResult FileMove(string source, string destination)
    {
        return _fileOperations.Move(source, destination);
    }

    public OperationResult FileCopy(string source, string destination)
    {
        return _fileOperations.Copy(source, destination);
    }

    public OperationResult FileDelete(string path)
    {
        return _fileOperations.Delete(path);
    }

    public OperationResult FileRename(string source, FileName name)
    {
        return _fileOperations.Rename(source, name);
    }
}