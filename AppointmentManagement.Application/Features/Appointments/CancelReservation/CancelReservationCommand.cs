using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Features.Appointments.CancelReservation;

public sealed record CancelReservationCommand
{
    public Guid AppointmentId { get; init; }

    public CancellationActor Actor { get; init; }
}