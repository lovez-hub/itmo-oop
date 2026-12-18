using Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ParserChain;

public abstract class CommandHandlerBase : ICommandHandlerLink
{
    private ICommandHandlerLink? _next;

    public abstract OperationResult Handle(string command, params string[] args);

    public ICommandHandlerLink AddNext(ICommandHandlerLink link)
    {
        if (_next is null)
        {
            _next = link;
        }
        else
        {
            _next.AddNext(link);
        }

        return this;
    }

    protected OperationResult CallNext(string command, params string[] args)
    {
        return _next?.Handle(command, args) ?? new OperationResult.Failure("Unknown command");
    }
}