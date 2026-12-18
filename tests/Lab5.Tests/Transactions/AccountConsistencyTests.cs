using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Results;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Accounts;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.Transactions;

public class AccountConsistencyTests
{
    [Fact]
    public void HistoryIsASnapshot()
    {
        Account account = CreateAccount();
        IReadOnlyCollection<Transaction> history = account.Transactions;
        account.Deposit(new Money(10));
        Assert.Empty(history);
        Assert.Single(account.Transactions);
    }

    [Fact]
    public void RejectsEmptyTransactionsAndOverflow()
    {
        Account account = CreateAccount();
        Assert.IsType<WithdrawalResult.Failure>(account.Withdrawal(new Money(0)));
        Assert.IsType<DepositResult.Failure>(account.Deposit(new Money(0)));
        Assert.IsType<DepositResult.Failure>(account.Deposit(new Money(decimal.MaxValue)));
        Assert.Empty(account.Transactions);
        Assert.Equal(100m, account.Balance.Value);
    }

    [Fact]
    public void WithdrawalsCannotSpendTheSameBalanceTwice()
    {
        Account account = CreateAccount();
        Parallel.For(0, 500, _ => account.Withdrawal(new Money(1)));
        Assert.Equal(0m, account.Balance.Value);
        Assert.Equal(100, account.Transactions.Count);
        Assert.Equal(
            Enumerable.Range(0, 100).Reverse().Select(x => (decimal)x),
            account.Transactions.Select(x => x.BalanceAfter.Value));
    }

    [Fact]
    public async Task CancelledSaveLeavesRepositoryEmpty()
    {
        var repository = new InMemoryAccountRepository();
        using var source = new CancellationTokenSource();
        source.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repository.SaveAsync(CreateAccount(), source.Token));
        Assert.Empty(await repository.GetAllAsync());
    }

    [Fact]
    public async Task DuplicateNumberCannotReplaceExistingAccount()
    {
        var repository = new InMemoryAccountRepository();
        Account original = CreateAccount();
        await repository.SaveAsync(original);
        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveAsync(CreateAccount()));
        Assert.Same(original, await repository.FindByNumberAsync(original.Number));
        Assert.Single(await repository.GetAllAsync());
    }

    private static Account CreateAccount()
    {
        return new Account(AccountId.New(), new AccountNumber("test"), new Money(100), new PinCode("1234"));
    }
}
