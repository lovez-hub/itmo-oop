using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Accounts;

public class InMemoryAccountRepository : IAccountRepository
{
    private readonly Dictionary<AccountId, Account> _accounts = new();

    public Task SaveAsync(Account account, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);

        _accounts[account.Id] = account;
        return Task.CompletedTask;
    }

    public Task<Account?> FindByIdAsync(AccountId accountId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(accountId);
        _accounts.TryGetValue(accountId, out Account? account);

        return Task.FromResult(account);
    }

    public Task<Account?> FindByNumberAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(accountNumber);
        Account? account = _accounts.Values
            .FirstOrDefault(a => a.Number.Equals(accountNumber));
        return Task.FromResult(account);
    }

    public Task<IReadOnlyCollection<Account>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<Account> accounts = _accounts.Values.ToList().AsReadOnly();
        return Task.FromResult(accounts);
    }
}