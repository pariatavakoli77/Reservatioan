
namespace IdentityAccessManagement.Application.Models;

public sealed record OtpRequestInfo(
    DateTime ExpiresAtUtc,
    int ResendAfterSeconds
);
