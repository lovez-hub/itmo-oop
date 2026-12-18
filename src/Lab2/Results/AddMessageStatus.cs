namespace Itmo.ObjectOrientedProgramming.Lab2.Results;

public abstract record AddMessageStatus
{
    private AddMessageStatus() { }

    public sealed record Readed(string MessageTitle) : AddMessageStatus
    {
        public override string ToString() => $"{MessageTitle} is readed";
    }

    public sealed record AlreadyReaded(string MessageTitle) : AddMessageStatus
    {
        public override string ToString() => $"{MessageTitle} is already readed";
    }

    public sealed record Unreaded(string MessageTitle) : AddMessageStatus
    {
        public override string ToString() => $"{MessageTitle} is unreaded";
    }

    public sealed record NotFound(string MessageTitle) : AddMessageStatus
    {
        public override string ToString() => $"{MessageTitle} not found";
    }
}