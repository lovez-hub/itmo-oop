using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class DisconnectCommand(IFileSystem fileSystem) : ICommand
{
    public OperationResult Execute()
    {
        return fileSystem.Disconnect();
    }
}