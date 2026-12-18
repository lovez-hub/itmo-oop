using Itmo.ObjectOrientedProgramming.Lab5.Domain.Results;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

public class Account
{
    private readonly Lock _sync = new();

    private readonly List<Transaction> _transactions;

    private Money _balance;

    public AccountNumber Number { get; }

    public AccountId Id { get; }

    public Money Balance
    {
        get
        {
            lock (_sync)
            {
                return _balance;
            }
        }
    }

    public PinCode PinCode { get; }

    public DateTime CreatedAt { get; }

    public IReadOnlyCollection<Transaction> Transactions
    {
        get
        {
            lock (_sync)
            {
                return _transactions.ToArray();
            }
        }
    }

    public Account(
        AccountId id,
        AccountNumber number,
        Money balance,
        PinCode pinCode,
        IEnumerable<Transaction>? transactions = null)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Number = number ?? throw new ArgumentNullException(nameof(number));
        _balance = balance ?? throw new ArgumentNullException(nameof(balance));
        PinCode = pinCode;
        CreatedAt = DateTime.Now;
        _transactions = transactions?.ToList() ?? new List<Transaction>();
    }

    public DepositResult Deposit(Money amount)
    {
        lock (_sync)
        {
            if (amount.Value == 0 || decimal.MaxValue - amount.Value < _balance.Value)
                return new DepositResult.Failure("Invalid deposit amount");

            _balance = _balance.Add(amount);
            _transactions.Add(Transaction.CreateDeposit(amount, _balance));
            return new DepositResult.Success(_balance);
        }
    }

    public WithdrawalResult Withdrawal(Money amount)
    {
        lock (_sync)
        {
            if (amount.Value == 0)
                return new WithdrawalResult.Failure("Invalid withdrawal amount");

            if (!_balance.IsGreaterOrEqual(amount))
                return new WithdrawalResult.InsufficientBalance("Insufficient funds");

            _balance = _balance.Subtract(amount);
            _transactions.Add(Transaction.CreateWithdrawal(amount, _balance));
            return new WithdrawalResult.Success(_balance);
        }
    }

    public bool VerifyPinCode(PinCode pinCode)
    {
        return PinCode.Equals(pinCode);
    }
}