using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Application.Common;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Application.Features.Appointments.CreateAppointment;

public sealed class CreateAppointmentCommandHandler
{
    private readonly IAppointmentRepository _appointmentRepository;

    public CreateAppointmentCommandHandler(
        IAppointmentRepository appointmentRepository)
    {
        _appointmentRepository = appointmentRepository;
    }

    public async Task<Result<Guid>> HandleAsync(
        CreateAppointmentCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var appointment = new Appointment(
            command.DoctorId,
            command.StartsAtUtc,
            command.EndsAtUtc,
            command.RegularPrice,
            DateTimeOffset.UtcNow);

            await _appointmentRepository.AddRangeAsync(
                new[] { appointment },
                cancellationToken);

            await _appointmentRepository.SaveChangesAsync(
                cancellationToken);

            return Result<Guid>.Success(appointment.Id);
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(ex.Message);
        }
    }
}