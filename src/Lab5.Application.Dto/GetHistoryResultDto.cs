namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;

public abstract record GetHistoryResultDto
{
    private GetHistoryResultDto() { }

    public sealed record Success(IReadOnlyCollection<TransactionDto> Transactions) : GetHistoryResultDto;

    public sealed record Failure(string Message) : GetHistoryResultDto;
}