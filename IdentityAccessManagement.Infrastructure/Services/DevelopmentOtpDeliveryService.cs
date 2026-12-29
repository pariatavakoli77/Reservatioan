
using IdentityAccessManagement.Application.Interfaces;
using IdentityAccessManagement.Domain.ValueObjects;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IdentityAccessManagement.Infrastructure.Services;

public sealed class DevelopmentOtpDeliveryService
    : IOtpDeliveryService
{
    private readonly ILogger<DevelopmentOtpDeliveryService> _logger;
    private readonly IHostEnvironment _environment;

    public DevelopmentOtpDeliveryService(
        ILogger<DevelopmentOtpDeliveryService> logger,
        IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public Task SendAsync(
        PhoneNumber phoneNumber,
        string code,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_environment.IsDevelopment())
        {
            throw new InvalidOperationException(
                "Development OTP delivery cannot be used in production.");
        }

        _logger.LogWarning(
            "Development OTP for {PhoneNumber}: {Code}",
            phoneNumber.Value,
            code);

        return Task.CompletedTask;
    }
}
