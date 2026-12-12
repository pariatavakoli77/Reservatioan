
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
}
