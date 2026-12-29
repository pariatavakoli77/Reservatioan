
using AppointmentManagement.Domain.Enums;
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Domain.Entities;

public class Appointment
{
    private readonly List<AppointmentReservation> _reservations = new();

    public Guid Id { get; private set; }
    public Guid DoctorId { get; private set; }
    public DateTimeOffset StartsAtUtc { get; private set; }
    public DateTimeOffset EndsAtUtc { get; private set; }
    public decimal RegularPrice { get; private set; }
    public AppointmentType Type { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public IReadOnlyCollection<AppointmentReservation> Reservations
        => _reservations.AsReadOnly();
    public AppointmentReservation? ActiveReservation
        => _reservations.FirstOrDefault(x =>
            x.Status == ReservationStatus.PendingDoctorApproval ||
            x.Status == ReservationStatus.Confirmed);

    public decimal CurrentPrice =>
        Type == AppointmentType.Urgent
            ? RegularPrice * 0.70m
            : RegularPrice;

    private Appointment()
    {
    }

    public Appointment(
        Guid doctorId,
        DateTimeOffset startsAtUtc,
        DateTimeOffset endsAtUtc,
        decimal regularPrice,
        DateTimeOffset nowUtc)
    {
        if (doctorId == Guid.Empty)
            throw new DomainException("Doctor ID is required.");

        startsAtUtc = startsAtUtc.ToUniversalTime();
        endsAtUtc = endsAtUtc.ToUniversalTime();
        nowUtc = nowUtc.ToUniversalTime();

        if (startsAtUtc <= nowUtc)
            throw new DomainException(
                "Appointment must be in the future.");

        if (endsAtUtc <= startsAtUtc)
            throw new DomainException(
                "End time must be after start time.");

        if (regularPrice <= 0)
            throw new DomainException(
                "Regular price must be greater than zero.");

        Id = Guid.NewGuid();
        DoctorId = doctorId;
        StartsAtUtc = startsAtUtc;
        EndsAtUtc = endsAtUtc;
        RegularPrice = regularPrice;

        Type = AppointmentType.Regular;
        Status = AppointmentStatus.Available;
    }


    public AppointmentReservation Reserve(
    Guid patientId,
    decimal paidAmount,
    DateTimeOffset nowUtc)
    {
        if (Status != AppointmentStatus.Available)
            throw new DomainException(
                "Only available appointments can be reserved.");

        nowUtc = nowUtc.ToUniversalTime();

        if (StartsAtUtc <= nowUtc)
            throw new DomainException(
                "This appointment has already started.");

        if (paidAmount != CurrentPrice)
            throw new DomainException(
                "Paid amount does not match appointment price.");

        var reservation = new AppointmentReservation(
    Id,
    patientId,
    paidAmount,
    nowUtc);

        _reservations.Add(reservation);

        Status = AppointmentStatus.Reserved;

        return reservation;
    }


    public void ConfirmReservation(DateTimeOffset nowUtc)
    {
        var reservation = ActiveReservation;

        if (reservation is null)
            throw new DomainException(
                "No active reservation was found.");

        reservation.Confirm(nowUtc);

        Status = AppointmentStatus.Confirmed;
    }


    public decimal CancelReservation(
        CancellationActor actor,
        DateTimeOffset nowUtc)
    {
        var reservation = ActiveReservation;

        if (reservation is null ||
            reservation.Status != ReservationStatus.Confirmed)
        {
            throw new DomainException(
                "No confirmed reservation was found.");
        }

        nowUtc = nowUtc.ToUniversalTime();

        if (nowUtc >= StartsAtUtc)
            throw new DomainException(
                "An appointment cannot be cancelled after it has started.");

        var remainingTime = StartsAtUtc - nowUtc;

        bool isUrgent = remainingTime < TimeSpan.FromHours(24);

        decimal refundAmount = reservation.Cancel(
            actor,
            nowUtc,
            isUrgent);

        Type = isUrgent
            ? AppointmentType.Urgent
            : AppointmentType.Regular;

        Status = AppointmentStatus.Available;

        return refundAmount;
    }

    public void MarkAsVisited()
    {
        var reservation = ActiveReservation;

        if (Status != AppointmentStatus.Confirmed ||
            reservation is null)
        {
            throw new DomainException(
                "Only confirmed appointments can be marked as visited.");
        }
        reservation.Complete();
        Status = AppointmentStatus.Visited;
    }


    public decimal RejectReservation(DateTimeOffset nowUtc)
    {
        var reservation = ActiveReservation;

        if (reservation is null ||
            reservation.Status != ReservationStatus.PendingDoctorApproval)
        {
            throw new DomainException(
                "No pending reservation was found.");
        }

        decimal refundAmount = reservation.Reject(nowUtc);

        Status = AppointmentStatus.Available;

        return refundAmount;
    }


    public decimal ExpireReservation(DateTimeOffset nowUtc)
    {
        var reservation = ActiveReservation;

        if (reservation is null ||
            reservation.Status != ReservationStatus.PendingDoctorApproval)
        {
            throw new DomainException(
                "No pending reservation was found.");
        }

        decimal refundAmount = reservation.Expire(nowUtc);

        Status = AppointmentStatus.Available;

        return refundAmount;
    }

}
