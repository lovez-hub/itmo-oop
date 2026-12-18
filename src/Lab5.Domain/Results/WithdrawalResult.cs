using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Results;

public abstract record WithdrawalResult
{
    private WithdrawalResult() { }

    public sealed record Success(Money NewBalance) : WithdrawalResult;

    public sealed record InsufficientBalance(string Message) : WithdrawalResult;

    public sealed record Failure(string Message) : WithdrawalResult;
}