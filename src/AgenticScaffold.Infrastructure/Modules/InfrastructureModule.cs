using AgenticScaffold.Domain.Abstractions;
using AgenticScaffold.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgenticScaffold.Infrastructure.Modules;

public class InfrastructureModule : IModule
{
    public int Order => 10; // After observability

    public IServiceCollection Register(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Future: Add repositories, external service clients here

        return services;
    }
}
