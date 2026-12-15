namespace AppointmentManagement.Application.Features.Appointments.ConfirmAppointmentReservation;

public sealed record ConfirmAppointmentReservationCommand
{
    public Guid AppointmentId { get; init; }
}