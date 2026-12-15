namespace AppointmentManagement.Application.Features.Appointments.MarkAppointmentAsVisited;

public sealed record MarkAppointmentAsVisitedCommand
{
    public Guid AppointmentId { get; init; }
}
