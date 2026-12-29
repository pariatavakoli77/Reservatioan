namespace ReservatioanWebApplication.Contracts.Doctors;

public sealed class RejectDoctorRequest
{
    public string Reason { get; set; } = string.Empty;
}