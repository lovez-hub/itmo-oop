using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Mods;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.ConnectionCommandHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.FileCommandsHandler;
using Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.TreeCommandsHandler;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.CommandHandlerFactory;

public class CommandHandlerServiceFactory : ICommandHandlerServiceFactory
{
    private readonly IFileSystem _fileSystem;

    private readonly IModeFactory _modeFactory;

    public CommandHandlerServiceFactory(IFileSystem fileSystem, IModeFactory modeFactory)
    {
        _fileSystem = fileSystem;
        _modeFactory = modeFactory;
    }

    public ICommandHandlerService Create()
    {
        var connectHandler = new ConnectCommandHandler(_fileSystem, _modeFactory);

        connectHandler
            .AddNext(new DisconnectCommandHandler(_fileSystem))
            .AddNext(new FileDeleteCommandHandler(_fileSystem))
            .AddNext(new TreeListCommandHandler(_fileSystem))
            .AddNext(new FileMoveCommandHandler(_fileSystem))
            .AddNext(new TreeGoToCommandHandler(_fileSystem))
            .AddNext(new FileCopyCommandHandler(_fileSystem))
            .AddNext(new FileRenameCommandHandler(_fileSystem))
            .AddNext(new FileShowCommandHandler(_fileSystem, _modeFactory));

        return connectHandler;
    }
}