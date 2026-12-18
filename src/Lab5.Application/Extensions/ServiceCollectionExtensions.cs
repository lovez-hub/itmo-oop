using Itmo.ObjectOrientedProgramming.Lab5.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<ISessionContext, SessionContext>();
        collection.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);
        return collection;
    }
}