using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.TreeCommandsHandler;

public class TreeGoToCommandHandler : CommandHandlerBase
{
    private readonly IFileSystem _fileSystem;

    public TreeGoToCommandHandler(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public override OperationResult Handle(string command, params string[] args)
    {
        if (!command.Equals("tree", StringComparison.OrdinalIgnoreCase) ||
            !args[0].Equals("goto", StringComparison.OrdinalIgnoreCase))
        {
            return CallNext(command, args);
        }

        string path = args[1];
        return new TreeGoToCommand(_fileSystem, path).Execute();
    }
}