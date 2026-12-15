
namespace DoctorManagement.Application.Features.Doctors.ResubmitDoctorForVerification;

public sealed record ResubmitDoctorForVerificationCommand
{
    public Guid UserId { get; init; }
}
