using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Sessions;

public class AdminSession : ISession
{
    public SessionId Id { get; }

    public SessionType Type => SessionType.Admin;

    public AdminSession(SessionId id)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
    }
}