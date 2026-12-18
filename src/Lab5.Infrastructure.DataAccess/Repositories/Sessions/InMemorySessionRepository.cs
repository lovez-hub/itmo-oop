using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using System.Collections.Concurrent;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Sessions;

public class InMemorySessionRepository : ISessionRepository
{
    private readonly ConcurrentDictionary<SessionId, ISession> _sessions = new();

    public Task SaveAsync(ISession session, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(session);

        _sessions[session.Id] = session;

        return Task.CompletedTask;
    }

    public Task<ISession?> FindByIdAsync(SessionId sessionId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(sessionId);

        _sessions.TryGetValue(sessionId, out ISession? session);

        return Task.FromResult(session);
    }

    public Task DeleteAsync(SessionId sessionId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(sessionId);

        _sessions.TryRemove(sessionId, out _);

        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<ISession>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyCollection<ISession> sessions = _sessions.Values.ToList().AsReadOnly();

        return Task.FromResult(sessions);
    }
}