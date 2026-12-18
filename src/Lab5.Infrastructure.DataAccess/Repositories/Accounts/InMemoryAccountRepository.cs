using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Accounts;

public class InMemoryAccountRepository : IAccountRepository
{
    private readonly Lock _sync = new();

    private readonly Dictionary<AccountId, Account> _accounts = new();

    private readonly Dictionary<AccountNumber, AccountId> _numbers = new();

    public Task<bool> TryAddAsync(Account account, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        lock (_sync)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_accounts.ContainsKey(account.Id) || !_numbers.TryAdd(account.Number, account.Id))
                return Task.FromResult(false);

            _accounts.Add(account.Id, account);
            return Task.FromResult(true);
        }
    }

    public Task SaveAsync(Account account, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        lock (_sync)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_numbers.TryGetValue(account.Number, out AccountId? owner) && owner != account.Id)
                throw new InvalidOperationException("Account number already exists");

            if (_accounts.TryGetValue(account.Id, out Account? existing) && existing.Number != account.Number)
                throw new InvalidOperationException("Account number cannot change");

            _numbers[account.Number] = account.Id;
            _accounts[account.Id] = account;
            return Task.CompletedTask;
        }
    }

    public Task<Account?> FindByIdAsync(AccountId accountId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(accountId);
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult(_accounts.GetValueOrDefault(accountId));
        }
    }

    public Task<Account?> FindByNumberAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(accountNumber);
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult(_numbers.TryGetValue(accountNumber, out AccountId? id) ? _accounts[id] : null);
        }
    }

    public Task<IReadOnlyCollection<Account>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            return Task.FromResult<IReadOnlyCollection<Account>>(_accounts.Values.ToArray());
        }
    }
}