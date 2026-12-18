using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Services;
using Mediator;
using static Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions.GetBalanceOperation;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Transactions;

internal class GetBalanceOperationHandler : IRequestHandler<Query, Response>
{
    private readonly ISessionContext _context;

    public GetBalanceOperationHandler(ISessionContext context)
    {
        _context = context;
    }

    public async ValueTask<Response> Handle(Query request, CancellationToken cancellationToken)
    {
        SessionContextResult context = await _context.FindAccountAsync(request.SessionId, cancellationToken);

        return context switch
        {
            SessionContextResult.Success s => new Response(new GetBalanceResultDto.Success(s.Account.Balance.Value)),
            SessionContextResult.SessionNotFound => new Response(
                new GetBalanceResultDto.SessionNotFound("Session not found")),
            SessionContextResult.AccessDenied => new Response(
                new GetBalanceResultDto.UnauthorizedAccess("Access denied")),
            SessionContextResult.AccountNotFound => new Response(
                new GetBalanceResultDto.AccountNotFound("Account not found")),
            _ => new Response(new GetBalanceResultDto.UnauthorizedAccess("Unknown error")),
        };
    }
}