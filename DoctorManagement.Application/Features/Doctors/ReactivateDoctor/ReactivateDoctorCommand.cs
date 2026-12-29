
namespace DoctorManagement.Application.Features.Doctors.ReactivateDoctor;

public sealed record ReactivateDoctorCommand
{
    public Guid AdminUserId { get; init; }
    public Guid DoctorUserId { get; init; }
}
