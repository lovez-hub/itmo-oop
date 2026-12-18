using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileShowCommand(IFileSystem fileSystem, string path, IMode mode) : ICommand
{
    public OperationResult Execute()
    {
        return fileSystem.FileShow(path, mode);
    }
}