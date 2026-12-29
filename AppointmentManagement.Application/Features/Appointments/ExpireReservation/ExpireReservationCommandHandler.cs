using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Application.Common;
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Application.Features.Appointments.ExpireReservation;

public sealed class ExpireReservationCommandHandler
{
    private readonly IAppointmentRepository _appointmentRepository;

    public ExpireReservationCommandHandler(
        IAppointmentRepository appointmentRepository)
    {
        _appointmentRepository = appointmentRepository;
    }

    public async Task<Result<decimal>> HandleAsync(
        ExpireReservationCommand command,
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
            var refundAmount = appointment.ExpireReservation(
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