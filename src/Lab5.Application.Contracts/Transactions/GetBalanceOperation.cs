using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Mediator;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Transactions;

public static class GetBalanceOperation
{
    public sealed record Query(Guid SessionId) : IRequest<Response>;

    public sealed record Response(GetBalanceResultDto Result);
}