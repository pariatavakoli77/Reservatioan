
using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using AppointmentManagement.Application.Common.Exceptions;

namespace AppointmentManagement.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppointmentManagementDbContext _context;

    public AppointmentRepository(AppointmentManagementDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Appointment>>
        GetByDoctorAndDateRangeAsync(
            Guid doctorId,
            DateTimeOffset rangeStartUtc,
            DateTimeOffset rangeEndUtc,
            CancellationToken cancellationToken)
    {
        return await _context.Appointments
            .Where(x =>
                x.DoctorId == doctorId &&
                x.StartsAtUtc < rangeEndUtc &&
                x.EndsAtUtc > rangeStartUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRangeAsync(
        IReadOnlyCollection<Appointment> appointments,
        CancellationToken cancellationToken)
    {
        await _context.Appointments.AddRangeAsync(
            appointments,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Appointment?> GetByIdWithReservationsAsync(
        Guid appointmentId,
        CancellationToken cancellationToken)
    {
        return await _context.Appointments
            .Include(x => x.Reservations)
            .FirstOrDefaultAsync(
                x => x.Id == appointmentId,
                cancellationToken);
    }

    public async Task<bool> HasActiveReservationOverlapAsync(
        Guid patientId,
        DateTimeOffset startsAtUtc,
        DateTimeOffset endsAtUtc,
        Guid excludedAppointmentId,
        CancellationToken cancellationToken)
    {
        return await _context.Appointments
            .AnyAsync(
                appointment =>
                    appointment.Id != excludedAppointmentId &&
                    appointment.StartsAtUtc < endsAtUtc &&
                    appointment.EndsAtUtc > startsAtUtc &&
                    appointment.Reservations.Any(reservation =>
                        reservation.PatientId == patientId &&
                        (
                            reservation.Status == ReservationStatus.PendingDoctorApproval ||
                            reservation.Status == ReservationStatus.Confirmed
                        )),
                cancellationToken);
    }



    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new AppointmentConcurrencyException();
        }
    }


}
