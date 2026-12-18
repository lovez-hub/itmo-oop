using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileRenameCommand(IFileSystem fileSystem, string path, FileName name) : ICommand
{
    public OperationResult Execute()
    {
        return fileSystem.FileRename(path, name);
    }
}