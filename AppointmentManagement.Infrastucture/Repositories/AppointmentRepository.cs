
using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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
}
