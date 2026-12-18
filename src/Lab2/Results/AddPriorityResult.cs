namespace Itmo.ObjectOrientedProgramming.Lab2.Results;

public abstract record AddPriorityResult
{
    private AddPriorityResult() { }

    public sealed record HighPriority(string Title, int Priority = 10) : AddPriorityResult
    {
        public override string ToString() => $"[HighPriority] {Title} ({Priority})";
    }

    public sealed record LowPriority(string Title, int Priority = 5) : AddPriorityResult
    {
        public override string ToString() => $"[LowPriority] {Title} ({Priority})";
    }
}