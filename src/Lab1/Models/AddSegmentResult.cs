namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public abstract record AddSegmentResult
{
    private AddSegmentResult() { }

    public sealed record Success : AddSegmentResult;

    public sealed record Failure : AddSegmentResult;
}