namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;

public abstract record GetBalanceResultDto
{
    private GetBalanceResultDto() { }

    public sealed record Success(decimal Amount) : GetBalanceResultDto;

    public sealed record SessionNotFound(string Message) : GetBalanceResultDto;

    public sealed record AccountNotFound(string Message) : GetBalanceResultDto;

    public sealed record UnauthorizedAccess(string Message) : GetBalanceResultDto;
}