using AgenticScaffold.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;

namespace AgenticScaffold.Domain.Extensions;

public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Configure middleware for all modules in order.
    /// </summary>
    public static IApplicationBuilder ConfigureModules(
        this IApplicationBuilder app,
        params IModule[] modules)
    {
        foreach (var module in modules.OrderBy(m => m.Order))
        {
            module.Configure(app);
        }

        return app;
    }
}
