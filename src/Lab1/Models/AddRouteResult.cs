namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public abstract record AddRouteResult
{
    private AddRouteResult() { }

    public sealed record Success : AddRouteResult;

    public sealed record Failure : AddRouteResult;
}