
using IdentityAccessManagement.Domain.Enums;

namespace IdentityAccessManagement.Application.Features.Authentication.VerifyOtp;

public sealed record VerifyOtpCommand(
    string PhoneNumber,
    string Code,
    OtpPurpose Purpose
);
