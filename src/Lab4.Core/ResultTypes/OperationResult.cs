namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ResultTypes;

public abstract record OperationResult
{
    private OperationResult() { }

    public sealed record Success(string Text) : OperationResult
    {
        public override string ToString() => Text;
    }

    public sealed record Failure(string Text) : OperationResult
    {
        public override string ToString() => Text;
    }

    public sealed record TreeDisplay(string Text) : OperationResult
    {
        public override string ToString() => Text;
    }

    public sealed record FileContent(string Path, string Text) : OperationResult
    {
        public override string ToString()
        {
            return $"\n{Text}\nSuccessfully showed file:{Path}";
        }
    }
}