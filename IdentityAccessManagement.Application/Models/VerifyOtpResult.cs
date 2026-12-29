
namespace IdentityAccessManagement.Application.Models;

public sealed record VerifyOtpResult(
    bool IsPhoneNumberVerified,
    UserAccountInfo? User,
    AccessTokenInfo? AccessToken
);
