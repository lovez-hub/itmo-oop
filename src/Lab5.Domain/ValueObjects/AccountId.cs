namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

public sealed record AccountId
{
    public Guid Value { get; }

    public AccountId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("The value cannot be empty", nameof(value));
        }

        Value = value;
    }

    public static AccountId New() => new AccountId(Guid.NewGuid());
}