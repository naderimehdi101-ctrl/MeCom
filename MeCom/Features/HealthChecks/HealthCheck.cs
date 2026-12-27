using Microsoft.AspNetCore.Diagnostics.HealthChecks;


namespace MeCom.Features.HealthChecks;

public sealed class SqliteHealthCheck(MeComDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken ct = default)
    {
        var canConnect = await db.Database.CanConnectAsync(ct);
        
        return canConnect ? HealthCheckResult.Healthy("Sqlite database is reachable") :
            HealthCheckResult.Unhealthy("Cannot connect to Sqlite database");
    }
}

public static class HealthCheckEndpoints
{
    public static IServiceCollection AddMeComHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<SqliteHealthCheck>("sqlite", tags:["ready"]);
            
        return services;    
    }
    
    public static IEndpointRouteBuilder MapHealthCheckEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health");
        
        return app;
    }
}