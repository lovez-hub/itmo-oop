namespace Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

public readonly record struct Attack
{
    public int Value { get; }

    public bool IsPositive => Value > 0;

    public Attack(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Attack cannot be negative", nameof(value));
        }

        Value = value;
    }

    private Attack Multiply(int multiplier)
    {
        if (multiplier < 0)
        {
            throw new ArgumentException("Multiplier cannot be negative", nameof(multiplier));
        }

        return new Attack(Value * multiplier);
    }

    private Attack Increase(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        }

        return new Attack(Value + amount);
    }

    private Attack Decrease(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        }

        if (amount >= Value)
        {
            return new Attack(0);
        }

        return new Attack(Value - amount);
    }

    public static Attack operator +(Attack attack, int amount) => attack.Increase(amount);

    public static Attack operator -(Attack attack, int amount) => attack.Decrease(amount);

    public static Attack operator *(Attack attack, int multiplier) => attack.Multiply(multiplier);

    public static bool operator <(Attack attack, int amount) => attack.Value < amount;

    public static bool operator >(Attack attack, int amount) => attack.Value > amount;

    public static bool operator <=(Attack attack, int amount) => attack.Value <= amount;

    public static bool operator >=(Attack attack, int amount) => attack.Value >= amount;
}