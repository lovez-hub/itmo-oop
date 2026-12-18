using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;

public class FileDeleteCommandHandler : CommandHandlerBase
{
    private readonly IFileSystem _fileSystem;

    public FileDeleteCommandHandler(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public override OperationResult Handle(string command, params string[] args)
    {
        if (!command.Equals("file", StringComparison.OrdinalIgnoreCase) ||
            !args[0].Equals("delete", StringComparison.OrdinalIgnoreCase))
        {
            return CallNext(command, args);
        }

        string path = args[1];

        return new FileDeleteCommand(_fileSystem, path).Execute();
    }
}