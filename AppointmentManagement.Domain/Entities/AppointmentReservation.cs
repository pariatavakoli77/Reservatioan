
using AppointmentManagement.Domain.Enums;
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Domain.Entities;

public class AppointmentReservation
{
    private readonly List<AppointmentFile> _files = new();
    public Guid Id { get; private set; }
    public Guid AppointmentId { get; private set; }
    public Guid PatientId { get; private set; }
    public decimal PaidAmount { get; private set; }
    public decimal RefundAmount { get; private set; }
    public DateTimeOffset ReservedAtUtc { get; private set; }
    public DateTimeOffset? ClosedAtUtc { get; private set; }
    public ReservationStatus Status { get; private set; }
    public IReadOnlyCollection<AppointmentFile> Files
        => _files.AsReadOnly();

    private AppointmentReservation()
    {
    }

    internal AppointmentReservation(
        Guid appointmentId,
        Guid patientId,
        decimal paidAmount,
        DateTimeOffset reservedAtUtc)
    {
        if (appointmentId == Guid.Empty)
            throw new DomainException("Appointment ID is required.");

        if (patientId == Guid.Empty)
            throw new DomainException("Patient ID is required.");

        if (paidAmount <= 0)
            throw new DomainException(
                "Paid amount must be greater than zero.");

        Id = Guid.NewGuid();
        AppointmentId = appointmentId;
        PatientId = patientId;
        PaidAmount = paidAmount;
        ReservedAtUtc = reservedAtUtc.ToUniversalTime();

        Status = ReservationStatus.PendingDoctorApproval;
    }

    internal void Confirm(DateTimeOffset nowUtc)
    {
        if (Status != ReservationStatus.PendingDoctorApproval)
            throw new DomainException(
                "Only pending reservations can be confirmed.");

        nowUtc = nowUtc.ToUniversalTime();

        if (nowUtc >= ReservedAtUtc.AddHours(24))
            throw new DomainException(
                "The reservation approval deadline has passed.");

        Status = ReservationStatus.Confirmed;
    }

    internal decimal Reject(DateTimeOffset nowUtc)
    {
        EnsurePending();

        nowUtc = nowUtc.ToUniversalTime();

        if (nowUtc >= ReservedAtUtc.AddHours(24))
            throw new DomainException(
                "The reservation approval deadline has passed. It must expire instead.");

        RefundAmount = PaidAmount;
        Status = ReservationStatus.Rejected;
        ClosedAtUtc = nowUtc;

        return RefundAmount;
    }

    internal decimal Expire(DateTimeOffset nowUtc)
    {
        EnsurePending();

        nowUtc = nowUtc.ToUniversalTime();

        if (nowUtc < ReservedAtUtc.AddHours(24))
            throw new DomainException(
                "The reservation cannot expire before its deadline.");

        RefundAmount = PaidAmount;
        Status = ReservationStatus.Expired;
        ClosedAtUtc = nowUtc;

        return RefundAmount;
    }

    internal decimal Cancel(
        CancellationActor actor,
        DateTimeOffset nowUtc,
        bool isUrgent)
    {
        if (Status != ReservationStatus.Confirmed)
            throw new DomainException(
                "Only confirmed reservations can be cancelled.");

        if (actor != CancellationActor.Patient &&
            actor != CancellationActor.Doctor)
        {
            throw new DomainException("Invalid cancellation actor.");
        }

        nowUtc = nowUtc.ToUniversalTime();

        decimal refundPercentage =
            actor == CancellationActor.Patient && isUrgent
                ? 0.50m
                : 1.00m;

        RefundAmount = PaidAmount * refundPercentage;

        Status = actor == CancellationActor.Patient
            ? ReservationStatus.CancelledByPatient
            : ReservationStatus.CancelledByDoctor;

        ClosedAtUtc = nowUtc;

        return RefundAmount;
    }

    internal void Complete()
    {
        if (Status != ReservationStatus.Confirmed)
            throw new DomainException(
                "Only confirmed reservations can be completed.");

        Status = ReservationStatus.Completed;
    }

    internal void AddFile(
        string fileName,
        string filePath,
        string fileType)
    {
        if (Status != ReservationStatus.PendingDoctorApproval &&
            Status != ReservationStatus.Confirmed)
        {
            throw new DomainException(
                "Files can only be added to active reservations.");
        }

        var file = new AppointmentFile(
            Id,
            fileName,
            filePath,
            fileType);

        _files.Add(file);
    }

    internal void RemoveFile(Guid fileId)
    {
        if (Status != ReservationStatus.PendingDoctorApproval &&
            Status != ReservationStatus.Confirmed)
        {
            throw new DomainException(
                "Files cannot be removed from inactive reservations.");
        }

        var file = _files.FirstOrDefault(x => x.Id == fileId);

        if (file is null)
            throw new DomainException("File was not found.");

        _files.Remove(file);
    }

    private void EnsurePending()
    {
        if (Status != ReservationStatus.PendingDoctorApproval)
            throw new DomainException(
                "Only pending reservations can be rejected or expired.");
    }
}
