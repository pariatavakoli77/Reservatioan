namespace AppointmentManagement.Application.Features.Appointments.ExpireReservation;

public sealed record ExpireReservationCommand
{
    public Guid AppointmentId { get; init; }
}