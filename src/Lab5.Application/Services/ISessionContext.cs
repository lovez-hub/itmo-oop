using Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Services;

public interface ISessionContext
{
    Task<SessionContextResult> FindAccountAsync(Guid sessionId, CancellationToken cancellationToken = default);
}

public abstract record SessionContextResult
{
    public sealed record Success(UserSession Session, Account Account) : SessionContextResult;

    public sealed record SessionNotFound : SessionContextResult;

    public sealed record AccessDenied : SessionContextResult;

    public sealed record AccountNotFound : SessionContextResult;
}