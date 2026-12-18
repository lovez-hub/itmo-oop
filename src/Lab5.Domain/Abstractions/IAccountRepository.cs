using Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;

public interface IAccountRepository
{
    Task<Account?> FindByIdAsync(AccountId accountId, CancellationToken cancellationToken = default);

    Task<Account?> FindByNumberAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default);

    Task<bool> TryAddAsync(Account account, CancellationToken cancellationToken = default);

    Task SaveAsync(Account account, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Account>> GetAllAsync(CancellationToken cancellationToken = default);
}