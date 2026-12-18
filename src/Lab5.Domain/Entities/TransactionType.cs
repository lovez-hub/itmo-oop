namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

public abstract record TransactionType
{
    private TransactionType() { }

    public static TransactionType Deposit { get; } = new DepositType();

    public static TransactionType Withdrawal { get; } = new WithdrawalType();

    public abstract string Name { get; }

    public sealed record DepositType : TransactionType
    {
        public override string Name => "Deposit";
    }

    public sealed record WithdrawalType : TransactionType
    {
        public override string Name => "Withdrawal";
    }
}