
using IdentityAccessManagement.Application.Interfaces;
using IdentityAccessManagement.Infrastructure.Identity;
using IdentityAccessManagement.Infrastructure.Options;
using IdentityAccessManagement.Infrastructure.Persistence;
using IdentityAccessManagement.Infrastructure.Persistence.Repositories;
using IdentityAccessManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityAccessManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityAccessInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<IdentityAccessDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.MigrationsHistoryTable(
                        "__EFMigrationsHistory_Identity");
                });
        });

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = false;

                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<IdentityAccessDbContext>();


        services.AddOptions<JwtOptions>()
            .BindConfiguration("Jwt");

        services.AddOptions<OtpHashingOptions>()
            .BindConfiguration("Otp");

        services.AddScoped<IOtpChallengeRepository, OtpChallengeRepository>();

        services.AddSingleton<IOtpCodeGenerator, OtpCodeGenerator>();

        services.AddScoped<IOtpHasher, OtpHasher>();

        services.AddScoped<IUserAccountService, UserAccountService>();

        services.AddScoped<IAccessTokenService, AccessTokenService>();

        services.AddScoped<IOtpDeliveryService, DevelopmentOtpDeliveryService>();

        services.AddScoped<IUserRoleChecker, UserRoleChecker>();

        return services;
    }
}
