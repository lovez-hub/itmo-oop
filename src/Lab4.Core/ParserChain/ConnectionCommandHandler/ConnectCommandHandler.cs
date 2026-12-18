using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ModsParser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ConnectionCommandHandler;

public class ConnectCommandHandler : CommandHandlerBase
{
    private readonly IFileSystem _fileSystem;

    private readonly ModeParser _modeParser;

    public ConnectCommandHandler(IFileSystem fileSystem, IModeFactory modeFactory)
    {
        _fileSystem = fileSystem;
        _modeParser = new ModeParser(modeFactory);
    }

    public override OperationResult Handle(string command, params string[] args)
    {
        if (!command.Equals("connect", StringComparison.OrdinalIgnoreCase))
        {
            return CallNext(command, args);
        }

        if (args.Length < 1)
        {
            return new OperationResult.Failure("Usage: connect [Address] [-m Mode]");
        }

        string path = args[0];
        IMode mode = _modeParser.ParseMode(args);

        return new ConnectCommand(_fileSystem, mode, path).Execute();
    }
}