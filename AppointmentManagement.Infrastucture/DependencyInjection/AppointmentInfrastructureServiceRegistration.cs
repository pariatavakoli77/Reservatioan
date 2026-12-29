
using AppointmentManagement.Application.Abstractions.Payments;
using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Infrastructure.Persistence;
using AppointmentManagement.Infrastructure.Repositories;
using AppointmentManagement.Infrastructure.Services.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AppointmentManagement.Infrastructure.DependencyInjection;

public static class AppointmentInfrastructureServiceRegistration
{
    public static IServiceCollection AddAppointmentManagementInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection connection string was not found.");

        services.AddDbContext<AppointmentManagementDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sql => sql.MigrationsHistoryTable(
                    "__EFMigrationsHistory_Appointment")));

        services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        services.AddScoped<IAppointmentPaymentService, PaymentNotConfiguredService>();

        return services;
    }
}
