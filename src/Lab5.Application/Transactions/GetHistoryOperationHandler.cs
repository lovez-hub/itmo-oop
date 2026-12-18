using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Mapping;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Services;
using Mediator;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions.GetHistoryOperation;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Transactions;

internal class GetHistoryOperationHandler : IRequestHandler<Query, Response>
{
    private readonly ISessionContext _context;

    public GetHistoryOperationHandler(ISessionContext context)
    {
        _context = context;
    }

    public async ValueTask<Response> Handle(Query request, CancellationToken cancellationToken)
    {
        SessionContextResult context = await _context.FindAccountAsync(request.SessionId, cancellationToken);

        return context switch
        {
            SessionContextResult.Success s => new Response(
                new GetHistoryResultDto.Success(s.Account.Transactions.Select(t => t.AsDto()).ToList().AsReadOnly())),
            SessionContextResult.SessionNotFound => new Response(new GetHistoryResultDto.Failure("Session not found")),
            SessionContextResult.AccessDenied => new Response(new GetHistoryResultDto.Failure("Access denied")),
            SessionContextResult.AccountNotFound => new Response(new GetHistoryResultDto.Failure("Account not found")),
            _ => new Response(new GetHistoryResultDto.Failure("Unknown error")),
        };
    }
}