using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Application.Common;
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Application.Features.Appointments.CancelReservation;

public sealed class CancelReservationCommandHandler
{
    private readonly IAppointmentRepository _appointmentRepository;

    public CancelReservationCommandHandler(
        IAppointmentRepository appointmentRepository)
    {
        _appointmentRepository = appointmentRepository;
    }

    public async Task<Result<decimal>> HandleAsync(
        CancelReservationCommand command,
        CancellationToken cancellationToken = default)
    {
        var appointment =
            await _appointmentRepository.GetByIdWithReservationsAsync(
                command.AppointmentId,
                cancellationToken);

        if (appointment is null)
        {
            return Result<decimal>.Failure("Appointment was not found.");
        }

        try
        {
            var refundAmount = appointment.CancelReservation(
                command.Actor,
                DateTimeOffset.UtcNow);

            await _appointmentRepository.SaveChangesAsync(
                cancellationToken);

            return Result<decimal>.Success(refundAmount);
        }
        catch (DomainException ex)
        {
            return Result<decimal>.Failure(ex.Message);
        }
    }
}