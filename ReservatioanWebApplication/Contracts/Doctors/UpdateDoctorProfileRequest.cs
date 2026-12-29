using DoctorManagement.Domain.Enums;
using DoctorManagement.Domain.ValueObjects;

public sealed record UpdateDoctorProfileRequest
{
    public DoctorSpecialty Specialty { get; init; }
    public DoctorLicense License { get; init; }
    public decimal ConsultationFee { get; init; }
    public AppointmentDuration AppointmentDuration { get; init; }
    public DoctorAddress Address { get; init; } = default!;
}
