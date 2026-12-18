namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

public readonly record struct Depth
{
    private const int MinValue = 0;

    private const int MaxValue = 100;

    public int Value { get; }

    public Depth(int value)
    {
        if (value < MinValue)
        {
            throw new ArgumentException(
                $"Depth must be greater than or equal to {MinValue}.",
                nameof(value));
        }

        if (value > MaxValue)
        {
            throw new ArgumentException(
                $"Depth must be less than or equal to {MaxValue}.",
                nameof(value));
        }

        Value = value;
    }

    public override string ToString() => Value.ToString();

    public static Depth operator -(Depth depth, int value)
    {
        int newValue = depth.Value - value;
        if (newValue < 0)
        {
            return new Depth(0);
        }

        return new Depth(newValue);
    }
}