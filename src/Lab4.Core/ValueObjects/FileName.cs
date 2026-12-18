namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ValueObjects;

public readonly record struct FileName
{
    public string Value { get; }

    public FileName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "File name cannot be null or empty.",
                nameof(value));
        }

        if (value.Contains(Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            value.Contains(Path.AltDirectorySeparatorChar, StringComparison.Ordinal))
        {
            throw new ArgumentException(
                "File name cannot contain path separators.",
                nameof(value));
        }

        char[] invalidChars = Path.GetInvalidFileNameChars();
        if (value.Any(c => invalidChars.Contains(c)))
        {
            throw new ArgumentException(
                $"File name contains invalid characters. Invalid chars: {string.Join(", ", invalidChars)}",
                nameof(value));
        }

        Value = value;
    }

    public override string ToString() => Value;
}