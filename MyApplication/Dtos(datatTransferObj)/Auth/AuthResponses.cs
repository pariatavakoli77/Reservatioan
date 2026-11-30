namespace ReservatioanWebApplication.MyApplication.Dtos.Auth;

public class RequestOtpResponse
{
    public Guid ChallengeId { get; set; }

    public int ExpiresInSeconds { get; set; }
}

public class VerifyOtpResponse
{
    // برای ثبت‌نام بیمار یا پزشک
    public string? RegistrationTicket { get; set; }

    // برای ورود بیمار یا پزشک
    public string? AccessToken { get; set; }

    public string? Role { get; set; }

    public int ExpiresInSeconds { get; set; }
}

public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public int ExpiresInSeconds { get; set; }
}