
using DoctorManagement.Domain.Enums;
using DoctorManagement.Domain.ValueObjects;

namespace DoctorManagement.Application.Features.Doctors.RegisterDoctor;

public sealed record RegisterDoctorCommand
{
    public Guid UserId { get; init; }
    public string MedicalCode { get; init; } = null!;
    public DoctorSpecialty Specialty { get; init; }
    public DoctorLicense License { get; init; }
    public decimal ConsultationFee { get; init; }
    public AppointmentDuration AppointmentDuration { get; init; }
    public DoctorAddress Address { get; init; } = null!;
    public IReadOnlyCollection<DoctorWorkingHours> WorkingHours { get; init; }
        = Array.Empty<DoctorWorkingHours>();
}
