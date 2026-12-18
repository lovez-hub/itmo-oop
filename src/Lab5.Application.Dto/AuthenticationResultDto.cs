namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;

public abstract record AuthenticationResultDto
{
    private AuthenticationResultDto() { }

    public sealed record Success(Guid Id) : AuthenticationResultDto;

    public sealed record AccountNotFound(string Message) : AuthenticationResultDto;

    public sealed record InvalidPinCode(string Message) : AuthenticationResultDto;

    public sealed record InvalidSystemPassword(string Message) : AuthenticationResultDto;
}