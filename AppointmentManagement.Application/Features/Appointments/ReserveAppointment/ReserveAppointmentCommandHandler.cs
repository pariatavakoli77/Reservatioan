using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Application.Common;
using AppointmentManagement.Domain.Exceptions;

namespace AppointmentManagement.Application.Features.Appointments.ReserveAppointment;

public sealed class ReserveAppointmentCommandHandler
{
    private readonly IAppointmentRepository _appointmentRepository;

    public ReserveAppointmentCommandHandler(
        IAppointmentRepository appointmentRepository)
    {
        _appointmentRepository = appointmentRepository;
    }

    public async Task<Result<Guid>> HandleAsync(
        ReserveAppointmentCommand command,
        CancellationToken cancellationToken = default)
    {
        var appointment =
            await _appointmentRepository.GetByIdWithReservationsAsync(
                command.AppointmentId,
                cancellationToken);

        if (appointment is null)
        {
            return Result<Guid>.Failure("Appointment was not found.");
        }

        try
        {
            var hasOverlap =
                await _appointmentRepository.HasActiveReservationOverlapAsync(
                    command.PatientId,
                    appointment.StartsAtUtc,
                    appointment.EndsAtUtc,
                    appointment.Id,
                    cancellationToken);

            if (hasOverlap)
            {
                return Result<Guid>.Failure(
                    "Patient already has an appointment in this time range.");
            }

            var reservation = appointment.Reserve(
                command.PatientId,
                command.PaidAmount,
                DateTimeOffset.UtcNow);

            await _appointmentRepository.SaveChangesAsync(
                cancellationToken);

            return Result<Guid>.Success(reservation.Id);
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(ex.Message);
        }
    }
}