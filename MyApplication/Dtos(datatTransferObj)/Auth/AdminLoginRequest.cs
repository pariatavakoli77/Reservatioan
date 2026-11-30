using System.ComponentModel.DataAnnotations;

namespace ReservatioanWebApplication.MyApplication.Dtos.Auth;

public class AdminLoginRequest
{
    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}