
using DoctorManagement.Domain.Enums;
using DoctorManagement.Domain.ValueObjects;

public sealed record RegisterDoctorRequest
{
    public string MedicalCode { get; init; } = string.Empty;
    public decimal ConsultationFee { get; init; }
    public AppointmentDuration AppointmentDuration { get; init; }
    public DoctorAddress Address { get; init; } = default!;
    public DoctorSpecialty Specialty { get; init; }
    public DoctorLicense License { get; init; }
    public IReadOnlyCollection<DoctorWorkingHours> WorkingHours { get; init; }
        = Array.Empty<DoctorWorkingHours>();
}
