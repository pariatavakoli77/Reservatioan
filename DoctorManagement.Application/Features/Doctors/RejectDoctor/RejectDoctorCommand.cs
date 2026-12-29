
namespace DoctorManagement.Application.Features.Doctors.RejectDoctor;

public sealed record RejectDoctorCommand
{
    public Guid AdminUserId { get; init; }
    public Guid DoctorUserId { get; init; }
    public string Reason { get; init; } = null!;
}
