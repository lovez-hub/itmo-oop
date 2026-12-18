namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

public sealed record AccountNumber
{
    public string Value { get; }

    public AccountNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Account number cannot be empty.", nameof(value));
        }

        Value = value;
    }
}