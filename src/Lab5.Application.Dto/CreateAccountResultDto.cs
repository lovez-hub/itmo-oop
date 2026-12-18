using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;

public abstract record CreateAccountResultDto
{
    private CreateAccountResultDto() { }

    public sealed record Success(Account Account) : CreateAccountResultDto;

    public sealed record SessionNotFound() : CreateAccountResultDto;

    public sealed record UnauthorizedAccess : CreateAccountResultDto;

    public sealed record AccountAlreadyExists : CreateAccountResultDto;
}