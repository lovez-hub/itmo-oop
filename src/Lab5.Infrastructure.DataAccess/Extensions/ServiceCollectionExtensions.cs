using Itmo.ObjectOrientedProgramming.Lab5.Domain.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Configs;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Repositories.Sessions;
using Microsoft.Extensions.DependencyInjection;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.DataAccess.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureDataAccess(
        this IServiceCollection collection)
    {
        collection.AddSingleton<IAccountRepository, InMemoryAccountRepository>();
        collection.AddSingleton<ISessionRepository, InMemorySessionRepository>();
        collection.AddSingleton<ISystemConfigRepository, InMemorySystemConfigRepository>();

        return collection;
    }
}