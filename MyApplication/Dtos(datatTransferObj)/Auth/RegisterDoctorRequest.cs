using System.ComponentModel.DataAnnotations;

namespace ReservatioanWebApplication.MyApplication.Dtos.Auth;

public class RegisterDoctorRequest
{
    [Required]
    public string RegistrationTicket { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{10}$")]
    public string NationalCode { get; set; } = string.Empty;

    [Required]
    public string MedicalCode { get; set; } = string.Empty;
}