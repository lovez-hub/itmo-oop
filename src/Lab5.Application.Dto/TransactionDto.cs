namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;

public sealed record TransactionDto(Guid Id, string Type, DateTime Date, decimal Amount, decimal Balance);