using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Mediator;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions;

public static class WithdrawalOperation
{
    public sealed record Command(Guid Id, decimal Amount) : IRequest<Response>;

    public sealed record Response(WithdrawalResultDto Result);
}