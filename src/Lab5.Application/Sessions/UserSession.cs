using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;

public class UserSession : ISession
{
    public SessionId Id { get; }

    public SessionType Type => SessionType.User;

    public AccountId AccountId { get; }

    public UserSession(AccountId accountId, SessionId sessionId)
    {
        AccountId = accountId ?? throw new ArgumentNullException(nameof(accountId));
        Id = sessionId ?? throw new ArgumentNullException(nameof(sessionId));
    }
}