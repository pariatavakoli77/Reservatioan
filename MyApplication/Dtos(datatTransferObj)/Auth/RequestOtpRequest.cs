using System.ComponentModel.DataAnnotations;

namespace ReservatioanWebApplication.MyApplication.Dtos.Auth;

public class RequestOtpRequest
{
    [Required]
    [RegularExpression(@"^09\d{9}$")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public OtpPurpose Purpose { get; set; }
}
