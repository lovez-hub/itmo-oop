using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Services.Renders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.States;

public interface IFileSystemState
{
    OperationResult Connect(FileSystem fileSystem, string path, IMode mode);

    OperationResult Disconnect(FileSystem fileSystem);

    OperationResult TreeGoTo(string path);

    OperationResult TreeList(Depth depth, TreeRender render);

    OperationResult FileShow(string path, IMode mode);

    OperationResult FileMove(string source, string destination);

    OperationResult FileCopy(string source, string destination);

    OperationResult FileDelete(string path);

    OperationResult FileRename(string source, FileName name);
}