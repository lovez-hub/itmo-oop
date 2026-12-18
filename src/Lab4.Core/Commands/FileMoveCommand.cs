using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileMoveCommand(IFileSystem fileSystem, string sourcePath, string destinationPath) : ICommand
{
    public OperationResult Execute()
    {
        return fileSystem.FileMove(sourcePath, destinationPath);
    }
}