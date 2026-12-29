
using IdentityAccessManagement.Domain.ValueObjects;

namespace IdentityAccessManagement.Application.Interfaces;

public interface IOtpDeliveryService
{
    Task SendAsync(
        PhoneNumber phoneNumber,
        string code,
        CancellationToken cancellationToken = default);
}
