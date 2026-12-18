namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;

public abstract record DepositResultDto
{
    private DepositResultDto() { }

    public sealed record Success(decimal NewBalance) : DepositResultDto;

    public sealed record Failure(string Message) : DepositResultDto;
}