namespace Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

public readonly record struct Health
{
    public int Value { get; }

    public bool IsPositive => Value > 0;

    public Health(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Health cannot be negative", nameof(value));
        }

        Value = value;
    }

    private Health(int value, bool skipValidation)
    {
        Value = value;
    }

    private Health Increase(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        }

        return new Health(Value + amount, true);
    }

    private Health Decrease(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        }

        return new Health(Value - amount, true);
    }

    public static Health operator +(Health attack, int amount) => attack.Increase(amount);

    public static Health operator -(Health attack, int amount) => attack.Decrease(amount);

    public static bool operator <(Health attack, int amount) => attack.Value < amount;

    public static bool operator >(Health attack, int amount) => attack.Value > amount;

    public static bool operator <=(Health attack, int amount) => attack.Value <= amount;

    public static bool operator >=(Health attack, int amount) => attack.Value >= amount;
}