
using AppointmentManagement.Domain.Entities;

namespace AppointmentManagement.Application.Abstractions.Persistence;

public interface IAppointmentRepository
{
    Task<IReadOnlyCollection<Appointment>> GetByDoctorAndDateRangeAsync(
        Guid doctorId,
        DateTimeOffset rangeStartUtc,
        DateTimeOffset rangeEndUtc,
        CancellationToken cancellationToken);

    Task AddRangeAsync(
        IReadOnlyCollection<Appointment> appointments,
        CancellationToken cancellationToken);

    Task<Appointment?> GetByIdWithReservationsAsync(
        Guid appointmentId,
        CancellationToken cancellationToken);

    Task<bool> HasActiveReservationOverlapAsync(
        Guid patientId,
        DateTimeOffset startsAtUtc,
        DateTimeOffset endsAtUtc,
        Guid excludedAppointmentId,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}

