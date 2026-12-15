namespace AppointmentManagement.Application.Features.Appointments.RejectReservation;

public sealed record RejectReservationCommand
{
    public Guid AppointmentId { get; init; }
}