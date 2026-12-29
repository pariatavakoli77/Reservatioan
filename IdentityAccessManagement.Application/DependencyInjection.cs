
using IdentityAccessManagement.Application.Features.Authentication.RequestOtp;
using IdentityAccessManagement.Application.Features.Authentication.VerifyOtp;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityAccessManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityAccessApplication(
        this IServiceCollection services)
    {
        services.AddScoped<RequestOtpCommandHandler>();
        services.AddScoped<VerifyOtpCommandHandler>();

        services.AddSingleton<TimeProvider>(TimeProvider.System);

        return services;
    }
}
