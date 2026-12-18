namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

public sealed record FilePath
{
    public string Value { get; }

    public bool IsAbsolute { get; }

    public FilePath(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Path cannot be null or whitespace.", nameof(value));
        }

        Value = value;
        IsAbsolute = Path.IsPathFullyQualified(value);
    }

    public override string ToString()
    {
        return Value;
    }
}