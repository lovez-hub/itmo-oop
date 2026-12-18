using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services.Renders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.States;

public class DisconnectState : IFileSystemState
{
    public OperationResult Connect(FileSystem fileSystem, string path, IMode mode)
    {
        var absolutePath = new FilePath(mode.Connect(path));

        if (!absolutePath.IsAbsolute)
        {
            return new OperationResult.Failure("Connection path must be absolute");
        }

        if (!Directory.Exists(absolutePath.Value))
        {
            return new OperationResult.Failure($"Directory {absolutePath.Value} not found");
        }

        fileSystem.UpdateState(new ConnectState(absolutePath, absolutePath));
        return new OperationResult.Success($"Successfully connected to {absolutePath.Value}");
    }

    public OperationResult Disconnect(FileSystem fileSystem)
    {
        return new OperationResult.Failure("Not connected to any file system");
    }

    public OperationResult TreeGoTo(string path)
    {
        return new OperationResult.Failure("Not connected to any file system");
    }

    public OperationResult TreeList(Depth depth, TreeRender render)
    {
        return new OperationResult.Failure("Not connected to any file system");
    }

    public OperationResult FileShow(string path, IMode mode)
    {
        return new OperationResult.Failure("Not connected to any file system");
    }

    public OperationResult FileMove(string source, string destination)
    {
        return new OperationResult.Failure("Not connected to any file system");
    }

    public OperationResult FileCopy(string source, string destination)
    {
        return new OperationResult.Failure("Not connected to any file system");
    }

    public OperationResult FileDelete(string path)
    {
        return new OperationResult.Failure("Not connected to any file system");
    }

    public OperationResult FileRename(string source, FileName name)
    {
        return new OperationResult.Failure("Not connected to any file system");
    }
}