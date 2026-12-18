using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ConnectCommand(IFileSystem fileSystem, IMode mode, string path) : ICommand
{
    public OperationResult Execute()
    {
        return fileSystem.Connect(path, mode);
    }
}