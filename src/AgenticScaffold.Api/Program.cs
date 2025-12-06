using AgenticScaffold.Api.Modules;
using AgenticScaffold.Domain.Extensions;
using AgenticScaffold.Infrastructure.Modules;

var builder = WebApplication.CreateBuilder(args);

// Register all modules
builder.Services.AddModules(
    builder.Configuration,
    new ObservabilityModule(),
    new InfrastructureModule(),
    new ApiModule());

var app = builder.Build();

// Configure middleware via modules
app.ConfigureModules(
    new ObservabilityModule(),
    new InfrastructureModule(),
    new ApiModule());

// Map endpoints
app.MapOpenApi();

app.MapGet("/", () => Results.Ok(new { Status = "Running" }))
    .WithName("Root");

app.Run();
