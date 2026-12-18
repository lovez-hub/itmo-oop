using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain;

public interface ICommandHandlerService
{
    OperationResult Handle(string command, params string[] args);
}