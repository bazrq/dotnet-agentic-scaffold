using AgenticScaffold.Domain.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticScaffold.Domain.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register all modules in order.
    /// </summary>
    public static IServiceCollection AddModules(
        this IServiceCollection services,
        IConfiguration configuration,
        params IModule[] modules)
    {
        foreach (var module in modules.OrderBy(m => m.Order))
        {
            module.Register(services, configuration);
        }

        return services;
    }
}
