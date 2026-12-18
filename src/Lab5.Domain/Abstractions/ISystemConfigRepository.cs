namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;

public interface ISystemConfigRepository
{
    Task<bool> VerifySystemPasswordAsync(string password, CancellationToken cancellationToken = default);
}