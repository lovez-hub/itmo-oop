namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;

public abstract record WithdrawalResultDto
{
    private WithdrawalResultDto() { }

    public sealed record Success(decimal NewBalance) : WithdrawalResultDto;

    public sealed record InsufficientBalance(string Message) : WithdrawalResultDto;

    public sealed record Failure(string Message) : WithdrawalResultDto;
}