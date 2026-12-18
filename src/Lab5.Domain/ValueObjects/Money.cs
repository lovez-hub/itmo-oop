namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

public sealed record Money
{
    public decimal Value { get; }

    public Money(decimal value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative", nameof(value));
        }

        Value = value;
    }

    public Money Add(Money value)
    {
        return new Money(Value + value.Value);
    }

    public Money Subtract(Money value)
    {
        return new Money(Value - value.Value);
    }

    public bool IsGreaterOrEqual(Money value)
    {
        return Value >= value.Value;
    }
}