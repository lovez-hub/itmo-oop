using Itmo.ObjectOrientedProgramming.Lab5.Application.Dto;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Mapping;

public static class TransactionMapping
{
    public static TransactionDto AsDto(this Transaction transaction)
        => new TransactionDto(
            transaction.TransactionId,
            transaction.Type.Name,
            transaction.Date,
            transaction.Amount.Value,
            transaction.BalanceAfter.Value);
}