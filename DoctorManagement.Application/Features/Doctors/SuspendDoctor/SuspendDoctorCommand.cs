
namespace DoctorManagement.Application.Features.Doctors.SuspendDoctor;

public sealed record SuspendDoctorCommand
{
    public Guid AdminUserId { get; init; }
    public Guid DoctorUserId { get; init; }
}
