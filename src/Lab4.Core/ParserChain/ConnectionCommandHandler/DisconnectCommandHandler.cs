using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ConnectionCommandHandler;

public class DisconnectCommandHandler : CommandHandlerBase
{
    private readonly IFileSystem _fileSystem;

    public DisconnectCommandHandler(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public override OperationResult Handle(string command, params string[] args)
    {
        if (!command.Equals("disconnect", StringComparison.OrdinalIgnoreCase))
        {
            return CallNext(command, args);
        }

        return new DisconnectCommand(_fileSystem).Execute();
    }
}