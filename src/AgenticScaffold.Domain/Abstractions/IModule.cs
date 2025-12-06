using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticScaffold.Domain.Abstractions;

/// <summary>
/// Defines a module that can register services and configure middleware.
/// </summary>
public interface IModule
{
    /// <summary>
    /// Register services with the DI container.
    /// </summary>
    IServiceCollection Register(IServiceCollection services, IConfiguration configuration);

    /// <summary>
    /// Configure middleware pipeline. Default implementation is no-op.
    /// </summary>
    IApplicationBuilder Configure(IApplicationBuilder app) => app;

    /// <summary>
    /// Registration order. Lower values register first. Default is 0.
    /// </summary>
    int Order => 0;
}
