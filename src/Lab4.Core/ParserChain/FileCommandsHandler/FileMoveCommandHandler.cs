using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;

public class FileMoveCommandHandler : CommandHandlerBase
{
    private readonly IFileSystem _fileSystem;

    public FileMoveCommandHandler(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public override OperationResult Handle(string command, params string[] args)
    {
        if (!command.Equals("file", StringComparison.OrdinalIgnoreCase) ||
            !args[0].Equals("move", StringComparison.OrdinalIgnoreCase))
        {
            return CallNext(command, args);
        }

        string source = args[1];
        string destination = args[2];
        return new FileMoveCommand(_fileSystem, source, destination).Execute();
    }
}