using ReservatioanWebApplication.MyApplication.Dtos.Auth;

namespace MyApplication.Models;

public record OtpVerificationInfo(
    string PhoneNumber,
    OtpPurpose Purpose
);
