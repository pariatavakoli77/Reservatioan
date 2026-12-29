
namespace DoctorManagement.Application.Features.Doctors.VerifyDoctor;

public sealed record VerifyDoctorCommand
{
    public Guid AdminUserId { get; init; }
    public Guid DoctorUserId { get; init; }
}
