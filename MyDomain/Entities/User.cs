using MyDomain.Enums;
using ReservatioanWebApplication.MyDomain.Enums;

namespace ReservatioanWebApplication.MyDomain.Entities;

public class User
{
    public int Id { get; set; }

    // اطلاعات ورود ادمین
    public string? UserName { get; set; }
    public string? PasswordHash { get; set; }

    // اطلاعات مشترک حساب بیمار و پزشک
    public string? PhoneNumber { get; set; }
    public string? NationalCode { get; set; }

    public bool IsPhoneVerified { get; set; }

    public string? Email { get; set; }

    public UserRole Role { get; set; }

    public AccountStatus AccountStatus { get; set; }

    public Doctor? Doctor { get; set; }
    public Patient? Patient { get; set; }
}
