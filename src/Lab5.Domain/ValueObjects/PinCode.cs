namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

public readonly record struct PinCode
{
    public string Value { get; }

    public PinCode(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length != 4)
        {
            throw new ArgumentException("Pin code must contain exactly 4 characters.", nameof(value));
        }

        if (!value.All(char.IsDigit))
        {
            throw new ArgumentException("Pin code must contain only digits.", nameof(value));
        }

        Value = value;
    }
}