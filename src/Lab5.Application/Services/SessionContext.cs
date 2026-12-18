using Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Services;

public class SessionContext : ISessionContext
{
    private readonly ISessionRepository _sessionRepository;

    private readonly IAccountRepository _accountRepository;

    public SessionContext(ISessionRepository sessionRepository, IAccountRepository accountRepository)
    {
        _sessionRepository = sessionRepository;
        _accountRepository = accountRepository;
    }

    public async Task<SessionContextResult> FindAccountAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        if (sessionId == Guid.Empty)
            return new SessionContextResult.SessionNotFound();

        ISession? session = await _sessionRepository.FindByIdAsync(new SessionId(sessionId), cancellationToken);

        if (session is null)
            return new SessionContextResult.SessionNotFound();

        if (session is not UserSession userSession)
            return new SessionContextResult.AccessDenied();

        Account? account = await _accountRepository.FindByIdAsync(userSession.AccountId, cancellationToken);

        return account is null
            ? new SessionContextResult.AccountNotFound()
            : new SessionContextResult.Success(userSession, account);
    }
}