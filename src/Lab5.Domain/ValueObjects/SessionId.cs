namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

public sealed record SessionId
{
    public Guid Value { get; }

    public SessionId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Session ID cannot be empty", nameof(value));
        }

        Value = value;
    }

    public static SessionId New()
    {
        return new SessionId(Guid.NewGuid());
    }
}