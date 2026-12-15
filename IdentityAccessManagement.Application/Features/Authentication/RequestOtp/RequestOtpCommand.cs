
using IdentityAccessManagement.Domain.Enums;

namespace IdentityAccessManagement.Application.Features.Authentication.RequestOtp;

public sealed record RequestOtpCommand(
    string PhoneNumber,
    OtpPurpose Purpose
);
