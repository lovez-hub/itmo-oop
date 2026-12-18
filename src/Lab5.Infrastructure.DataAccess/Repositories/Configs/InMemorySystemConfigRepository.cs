using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Microsoft.Extensions.Configuration;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Configs;

public class InMemorySystemConfigRepository : ISystemConfigRepository
{
    private readonly IConfiguration _configuration;

    public InMemorySystemConfigRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<bool> VerifySystemPasswordAsync(string password, CancellationToken cancellationToken = default)
    {
        string? systemPassword = _configuration["SystemPassword"];
        return Task.FromResult(password.Equals(systemPassword, StringComparison.Ordinal));
    }
}