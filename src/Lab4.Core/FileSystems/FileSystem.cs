using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services.Renders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.States;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public class FileSystem : IFileSystem
{
    private readonly TreeRender _render;

    private IFileSystemState _state;

    public FileSystem(TreeRender render)
    {
        _state = new DisconnectState();
        _render = render;
    }

    public void UpdateState(IFileSystemState state)
    {
        _state = state;
    }

    public OperationResult Connect(string path, IMode mode)
    {
        return _state.Connect(this, path, mode);
    }

    public OperationResult Disconnect()
    {
        return _state.Disconnect(this);
    }

    public OperationResult TreeGoTo(string path)
    {
        return _state.TreeGoTo(path);
    }

    public OperationResult TreeList(Depth depth)
    {
        return _state.TreeList(depth, _render);
    }

    public OperationResult FileShow(string path, IMode mode)
    {
        return _state.FileShow(path, mode);
    }

    public OperationResult FileMove(string source, string destination)
    {
        return _state.FileMove(source, destination);
    }

    public OperationResult FileCopy(string source, string destination)
    {
        return _state.FileCopy(source, destination);
    }

    public OperationResult FileDelete(string path)
    {
        return _state.FileDelete(path);
    }

    public OperationResult FileRename(string source, FileName name)
    {
        return _state.FileRename(source, name);
    }
}