using System.ComponentModel.DataAnnotations;

namespace ReservatioanWebApplication.MyApplication.Dtos.Auth;

public class VerifyOtpRequest
{
    [Required]
    public Guid ChallengeId { get; set; }

    [Required]
    [StringLength(6, MinimumLength = 6)]
    public string Code { get; set; } = string.Empty;
}