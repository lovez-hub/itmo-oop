using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ModsParser;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;

public class FileShowCommandHandler : CommandHandlerBase
{
    private readonly IFileSystem _fileSystem;

    private readonly ModeParser _modeParser;

    public FileShowCommandHandler(IFileSystem fileSystem, IModeFactory modeFactory)
    {
        _fileSystem = fileSystem;
        _modeParser = new ModeParser(modeFactory);
    }

    public override OperationResult Handle(string command, params string[] args)
    {
        if (!command.Equals("file", StringComparison.OrdinalIgnoreCase) ||
            !args[0].Equals("show", StringComparison.OrdinalIgnoreCase))
        {
            return CallNext(command, args);
        }

        string path = args[1];
        IMode mode = _modeParser.ParseMode(args);

        return new FileShowCommand(_fileSystem, path, mode).Execute();
    }
}