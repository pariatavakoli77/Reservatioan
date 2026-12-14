using DoctorManagement.Application.Features.Doctors.RegisterDoctor;
using DoctorManagement.Application.Features.Doctors.UpdateDoctorProfile;
using DoctorManagement.Application.Features.Doctors.UpdateWorkingHours;
using DoctorManagement.Application.Features.Doctors.VerifyDoctor;
using DoctorManagement.Application.Features.Doctors.RejectDoctor;
using DoctorManagement.Application.Features.Doctors.SuspendDoctor;
using DoctorManagement.Application.Features.Doctors.ReactivateDoctor;
using DoctorManagement.Application.Features.Doctors.ResubmitDoctorForVerification;
using Microsoft.Extensions.DependencyInjection;

namespace DoctorManagement.Application;

public static class ConfigureLayer
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<RegisterDoctorCommandHandler>();
        services.AddScoped<UpdateDoctorProfileCommandHandler>();
        services.AddScoped<UpdateWorkingHoursCommandHandler>();
        services.AddScoped<VerifyDoctorCommandHandler>();
        services.AddScoped<RejectDoctorCommandHandler>();
        services.AddScoped<SuspendDoctorCommandHandler>();
        services.AddScoped<ReactivateDoctorCommandHandler>();
        services.AddScoped<ResubmitDoctorForVerificationCommandHandler>();

        return services;
    }
}