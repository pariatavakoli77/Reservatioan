using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Application.Common;
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Application.Features.Appointments.MarkAppointmentAsVisited;

public sealed class MarkAppointmentAsVisitedCommandHandler
{
    private readonly IAppointmentRepository _appointmentRepository;

    public MarkAppointmentAsVisitedCommandHandler(
        IAppointmentRepository appointmentRepository)
    {
        _appointmentRepository = appointmentRepository;
    }

    public async Task<Result> HandleAsync(
        MarkAppointmentAsVisitedCommand command,
        CancellationToken cancellationToken = default)
    {
        var appointment =
            await _appointmentRepository.GetByIdWithReservationsAsync(
                command.AppointmentId,
                cancellationToken);

        if (appointment is null)
        {
            return Result.Failure("Appointment was not found.");
        }

        try
        {
            appointment.MarkAsVisited();

            await _appointmentRepository.SaveChangesAsync(
                cancellationToken);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}