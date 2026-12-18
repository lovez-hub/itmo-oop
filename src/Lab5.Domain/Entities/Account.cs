using Itmo.ObjectOrientedProgramming.Lab5.Domain.Results;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

public class Account
{
    private readonly List<Transaction> _transactions;

    public AccountNumber Number { get; }

    public AccountId Id { get; }

    public Money Balance { get; private set; }

    public PinCode PinCode { get; }

    public DateTime CreatedAt { get; }

    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    public Account(
        AccountId id,
        AccountNumber number,
        Money balance,
        PinCode pinCode,
        IEnumerable<Transaction>? transactions = null)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Number = number ?? throw new ArgumentNullException(nameof(number));
        Balance = balance ?? throw new ArgumentNullException(nameof(balance));
        PinCode = pinCode;
        CreatedAt = DateTime.Now;
        _transactions = transactions?.ToList() ?? new List<Transaction>();
    }

    public DepositResult Deposit(Money amount)
    {
        Balance = Balance.Add(amount);
        _transactions.Add(Transaction.CreateDeposit(amount, Balance));
        return new DepositResult.Success(Balance);
    }

    public WithdrawalResult Withdrawal(Money amount)
    {
        if (!Balance.IsGreaterOrEqual(amount))
        {
            return new WithdrawalResult.InsufficientBalance("Insufficient funds");
        }

        Balance = Balance.Subtract(amount);
        _transactions.Add(Transaction.CreateWithdrawal(amount, Balance));
        return new WithdrawalResult.Success(Balance);
    }

    public bool VerifyPinCode(PinCode pinCode)
    {
        return PinCode.Equals(pinCode);
    }
}