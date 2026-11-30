
using MyApplication.Models;
using ReservatioanWebApplication.MyApplication.Dtos.Auth;

namespace ReservatioanWebApplication.MyApplication.Interfaces;

public interface IRegistrationTicketService
{
    Task<RegistrationTicketInfo> CreateAsync(
        string phoneNumber,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default
    );

    Task<RegistrationTicketClaims?> ValidateAndConsumeAsync(
        string ticket,
        OtpPurpose expectedPurpose,
        CancellationToken cancellationToken = default
    );
}
