using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;

public class FileRenameCommandHandler : CommandHandlerBase
{
    private readonly IFileSystem _fileSystem;

    public FileRenameCommandHandler(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public override OperationResult Handle(string command, params string[] args)
    {
        if (!command.Equals("file", StringComparison.OrdinalIgnoreCase) ||
            !args[0].Equals("rename", StringComparison.OrdinalIgnoreCase))
        {
            return CallNext(command, args);
        }

        string path = args[1];
        string name = args[2];

        return new FileRenameCommand(_fileSystem, path, new FileName(name)).Execute();
    }
}