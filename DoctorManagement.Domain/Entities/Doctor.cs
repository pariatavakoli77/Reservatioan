using DoctorManagement.Domain.Enums;
using DoctorManagement.Domain.ValueObjects;

namespace DoctorManagement.Domain.Entities;

public class Doctor
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string MedicalCode { get; private set; } = null!;
    public decimal ConsultationFee { get; private set; }
    public AppointmentDuration AppointmentDuration { get; private set; }
    public DoctorAddress Address { get; private set; } = null!;
    public DoctorVerificationStatus VerificationStatus { get; private set; }
    public string? RejectionReason { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public DoctorSpecialty Specialty { get; private set; }
    public DoctorLicense License { get; private set; }

    private readonly List<DoctorWorkingHours> _workingHours = new();
    public IReadOnlyCollection<DoctorWorkingHours> WorkingHours
        => _workingHours.AsReadOnly();

    private Doctor()
    {
        // For EF Core
    }

    public Doctor(
    Guid userId,
    string medicalCode,
    decimal consultationFee,
    AppointmentDuration appointmentDuration,
    DoctorAddress address,
    DoctorSpecialty specialty,
    DoctorLicense license,
    IEnumerable<DoctorWorkingHours> workingHours)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required.");

        if (string.IsNullOrWhiteSpace(medicalCode))
            throw new ArgumentException("Medical code is required.");

        if (consultationFee <= 0)
            throw new ArgumentException(
                "Consultation fee must be greater than zero.");

        if (!Enum.IsDefined(specialty))
            throw new ArgumentOutOfRangeException(nameof(specialty));

        if (!Enum.IsDefined(license))
            throw new ArgumentOutOfRangeException(nameof(license));

       

        Id = Guid.NewGuid();
        UserId = userId;
        MedicalCode = medicalCode.Trim();
        ConsultationFee = consultationFee;
        AppointmentDuration = appointmentDuration;
        Address = address ?? throw new ArgumentNullException(nameof(address));
        Specialty = specialty;
        License = license;
        UpdateWorkingHours(workingHours);
        VerificationStatus = DoctorVerificationStatus.PendingVerification;

        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void Verify()
    {
        if (VerificationStatus !=
            DoctorVerificationStatus.PendingVerification)
        {
            throw new InvalidOperationException(
                "Only pending doctors can be verified.");
        }

        VerificationStatus = DoctorVerificationStatus.Verified;
        RejectionReason = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Reject(string reason)
    {
        if (VerificationStatus !=
            DoctorVerificationStatus.PendingVerification)
        {
            throw new InvalidOperationException(
                "Only pending doctors can be rejected.");
        }

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Rejection reason is required.");

        VerificationStatus = DoctorVerificationStatus.Rejected;
        RejectionReason = reason.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Suspend()
    {
        if (VerificationStatus != DoctorVerificationStatus.Verified)
        {
            throw new InvalidOperationException(
                "Only verified doctors can be suspended.");
        }

        VerificationStatus = DoctorVerificationStatus.Suspended;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Reactivate()
    {
        if (VerificationStatus != DoctorVerificationStatus.Suspended)
        {
            throw new InvalidOperationException(
                "Only suspended doctors can be reactivated.");
        }

        VerificationStatus = DoctorVerificationStatus.Verified;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAddress(DoctorAddress newAddress)
    {
        Address = newAddress
            ?? throw new ArgumentNullException(nameof(newAddress));

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateConsultationFee(decimal newFee)
    {
        if (newFee <= 0)
            throw new ArgumentException(
                "Consultation fee must be greater than zero.");

        ConsultationFee = newFee;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateAppointmentDuration(
        AppointmentDuration newDuration)
    {
        if (!Enum.IsDefined(newDuration))
            throw new ArgumentOutOfRangeException(nameof(newDuration));

        AppointmentDuration = newDuration;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateWorkingHours(
    IEnumerable<DoctorWorkingHours> workingHours)
    {
        ArgumentNullException.ThrowIfNull(workingHours);

        var newWorkingHours = workingHours.ToList();

        var duplicateDays = newWorkingHours
            .GroupBy(x => x.Day)
            .Any(group => group.Count() > 1);

        if (duplicateDays)
        {
            throw new ArgumentException(
                "A doctor can have only one working period per day.");
        }

        _workingHours.Clear();
        _workingHours.AddRange(newWorkingHours);

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateSpecialty(DoctorSpecialty specialty)
    {
        if (!Enum.IsDefined(specialty))
            throw new ArgumentOutOfRangeException(nameof(specialty));

        Specialty = specialty;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateLicense(DoctorLicense license)
    {
        if (!Enum.IsDefined(license))
            throw new ArgumentOutOfRangeException(nameof(license));

        License = license;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ResubmitForVerification()
    {
        if (VerificationStatus != DoctorVerificationStatus.Rejected)
        {
            throw new InvalidOperationException(
                "Only rejected doctors can resubmit for verification.");
        }

        VerificationStatus = DoctorVerificationStatus.PendingVerification;
        RejectionReason = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
