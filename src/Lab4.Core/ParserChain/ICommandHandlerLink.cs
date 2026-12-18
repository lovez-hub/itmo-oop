namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain;

public interface ICommandHandlerLink : ICommandHandlerService
{
    ICommandHandlerLink AddNext(ICommandHandlerLink link);
}