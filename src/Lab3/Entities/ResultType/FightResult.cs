namespace Itmo.ObjectOrientedProgramming.Lab3.Entities.ResultType;

public abstract record FightResult
{
    private FightResult() { }

    public sealed record Win(string PlayerName) : FightResult { }

    public sealed record Draw() : FightResult;
}