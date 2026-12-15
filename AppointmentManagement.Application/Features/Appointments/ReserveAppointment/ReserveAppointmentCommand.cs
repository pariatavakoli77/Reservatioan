namespace AppointmentManagement.Application.Features.Appointments.ReserveAppointment;

public sealed record ReserveAppointmentCommand
{
    public Guid AppointmentId { get; init; }

    public Guid PatientId { get; init; }

    public decimal PaidAmount { get; init; }
}