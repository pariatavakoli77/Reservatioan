
using ReservatioanWebApplication.MyApplication.Dtos.Auth;

namespace MyApplication.Models;

public record RegistrationTicketClaims(
    string PhoneNumber,
    OtpPurpose Purpose
);
