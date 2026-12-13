
using DoctorManagement.Application.Interfaces;
using DoctorManagement.Infrastructure.Persistence.Contexts;
using DoctorManagement.Infrastructure.Repositories;
using DoctorManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DoctorManagement.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddDoctorManagementInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<DoctorManagementDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.MigrationsHistoryTable(
                        "__EFMigrationsHistory_Doctor");
                });
        });

        services.AddScoped<IDoctorRepository, DoctorRepository>();

        services.AddScoped<IUserAccessService, UserAccessService>();

        services.AddHealthChecks()
            .AddDbContextCheck<DoctorManagementDbContext>(
                "doctor-database",
                failureStatus: HealthStatus.Unhealthy);

        return services;
    }
}
