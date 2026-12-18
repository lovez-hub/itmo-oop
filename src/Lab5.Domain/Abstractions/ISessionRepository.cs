using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;

public interface ISessionRepository
{
    Task SaveAsync(ISession session, CancellationToken cancellationToken = default);

    Task<ISession?> FindByIdAsync(SessionId sessionId, CancellationToken cancellationToken = default);

    Task DeleteAsync(SessionId sessionId, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ISession>> GetAllAsync(CancellationToken cancellationToken = default);
}