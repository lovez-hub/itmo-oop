using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public interface IFileSystem
{
    OperationResult Connect(string path, IMode mode);

    OperationResult Disconnect();

    OperationResult TreeGoTo(string path);

    OperationResult TreeList(Depth depth);

    OperationResult FileShow(string path, IMode mode);

    OperationResult FileMove(string source, string destination);

    OperationResult FileCopy(string source, string destination);

    OperationResult FileDelete(string path);

    OperationResult FileRename(string source, FileName name);
}