
using MyApplication.Models;
using ReservatioanWebApplication.MyApplication.Dtos.Auth;

namespace ReservatioanWebApplication.MyApplication.Interfaces;

public interface IOtpService
{
    Task<OtpChallengeInfo> SendAsync(
        string phoneNumber,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default
    );

    Task<OtpVerificationInfo?> VerifyAsync(
        Guid challengeId,
        string code,
        CancellationToken cancellationToken = default
    );
}
