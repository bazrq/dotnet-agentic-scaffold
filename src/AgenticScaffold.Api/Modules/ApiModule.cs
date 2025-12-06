using AgenticScaffold.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AgenticScaffold.Api.Modules;

public class ApiModule : IModule
{
    public int Order => 20; // After infrastructure

    public IServiceCollection Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenApi();
        services.AddProblemDetails();

        // Future: Auth, rate limiting, API versioning

        return services;
    }

    public IApplicationBuilder Configure(IApplicationBuilder app)
    {
        var env = app.ApplicationServices.GetRequiredService<IHostEnvironment>();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseExceptionHandler();

        return app;
    }
}
