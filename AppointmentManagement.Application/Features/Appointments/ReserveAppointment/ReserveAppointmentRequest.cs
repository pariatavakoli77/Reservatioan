
namespace AppointmentManagement.Application.Features.Appointments.ReserveAppointment;

public sealed record ReserveAppointmentRequest
{
    public Guid AppointmentId { get; init; }
    public Guid RequestId { get; init; }
}
