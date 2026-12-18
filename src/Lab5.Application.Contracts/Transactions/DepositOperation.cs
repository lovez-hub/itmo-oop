using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Mediator;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions;

public static class DepositOperation
{
    public sealed record Command(Guid SessionId, decimal Amount) : IRequest<Response>;

    public sealed record Response(DepositResultDto Result);
}