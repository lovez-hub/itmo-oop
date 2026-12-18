using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeGoToCommand(IFileSystem fileSystem, string path) : ICommand
{
    public OperationResult Execute()
    {
        return fileSystem.TreeGoTo(path);
    }
}