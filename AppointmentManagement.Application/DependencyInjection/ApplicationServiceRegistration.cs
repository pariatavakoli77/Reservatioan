
using AppointmentManagement.Application.Features.Appointments.ReserveAppointment;
using Microsoft.Extensions.DependencyInjection;

namespace AppointmentManagement.Application.DependencyInjection;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddAppointmentManagementApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ReserveAppointmentCommandHandler>();
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
