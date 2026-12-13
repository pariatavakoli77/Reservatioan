using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using ReservatioanWebApplication.MyInfrastructure.Persistence.Contexts;

namespace MyInfrastructure;

public static class ConfigureLayer
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));


        // Register Health Checks services
        services.AddHealthChecks()
            // 1. Built-in EF Core database check
            .AddDbContextCheck<AppDbContext>("database", failureStatus: HealthStatus.Unhealthy)
                //.AddCheck<SampleHealthCheck>("sample"); 
            .AddCheck("Sample", () => HealthCheckResult.Healthy("A healthy result."));


        return services;
    }
}