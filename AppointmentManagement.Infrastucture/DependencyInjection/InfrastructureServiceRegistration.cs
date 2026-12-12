
using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Application.Features.Appointments.Commands.CreateAppointmentSchedule;
using AppointmentManagement.Infrastructure.Persistence;
using AppointmentManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace AppointmentManagement.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddAppointmentInfrastructure(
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

        services.AddScoped<CreateAppointmentScheduleHandler>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        return services;
    }
}
