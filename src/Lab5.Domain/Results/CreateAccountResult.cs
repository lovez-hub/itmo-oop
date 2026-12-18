using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Results;

public abstract record CreateAccountResult
{
    private CreateAccountResult() { }

    public sealed record Success(Account Account) : CreateAccountResult;

    public sealed record SessionNotFound : CreateAccountResult;

    public sealed record UnauthorizedAccess : CreateAccountResult;

    public sealed record AccountAlreadyExists : CreateAccountResult;
}