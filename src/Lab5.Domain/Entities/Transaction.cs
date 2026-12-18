using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

public class Transaction
{
    public Guid TransactionId { get; }

    public TransactionType Type { get; }

    public DateTime Date { get; }

    public Money Amount { get; }

    public Money BalanceAfter { get; }

    public Transaction(Guid id, TransactionType type, DateTime date, Money amount, Money balanceAfter)
    {
        TransactionId = id;
        Type = type;
        Date = date;
        Amount = amount;
        BalanceAfter = balanceAfter;
    }

    public static Transaction CreateDeposit(Money amount, Money balanceAfter)
    {
        return new Transaction(Guid.NewGuid(), TransactionType.Deposit, DateTime.Now, amount, balanceAfter);
    }

    public static Transaction CreateWithdrawal(Money amount, Money balanceAfter)
    {
        return new Transaction(Guid.NewGuid(), TransactionType.Withdrawal, DateTime.Now, amount, balanceAfter);
    }
}