namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain.CommandHandlerFactory;

public interface ICommandHandlerServiceFactory
{
    ICommandHandlerService Create();
}