
using DoctorManagement.Domain.Enums;
using DoctorManagement.Domain.ValueObjects;

namespace DoctorManagement.Application.Features.Doctors.UpdateDoctorProfile;

public sealed record UpdateDoctorProfileCommand
{
    public Guid UserId { get; init; }
    public DoctorSpecialty Specialty { get; init; }
    public DoctorLicense License { get; init; }
    public decimal ConsultationFee { get; init; }
    public AppointmentDuration AppointmentDuration { get; init; }
    public DoctorAddress Address { get; init; } = null!;
}
