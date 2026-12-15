using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Application.Common;
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Application.Features.Appointments.ConfirmAppointmentReservation;

public sealed class ConfirmAppointmentReservationCommandHandler
{
    private readonly IAppointmentRepository _appointmentRepository;

    public ConfirmAppointmentReservationCommandHandler(
        IAppointmentRepository appointmentRepository)
    {
        _appointmentRepository = appointmentRepository;
    }

    public async Task<Result> HandleAsync(
        ConfirmAppointmentReservationCommand command,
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
            appointment.ConfirmReservation(DateTimeOffset.UtcNow);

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