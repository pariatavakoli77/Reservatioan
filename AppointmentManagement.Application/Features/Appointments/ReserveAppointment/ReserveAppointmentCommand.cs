
namespace AppointmentManagement.Application.Features.Appointments.ReserveAppointment;

public sealed record ReserveAppointmentCommand
{
    public Guid AppointmentId { get; init; }

    public Guid PatientId { get; init; }

    // شناسه یکتای درخواست برای جلوگیری از پرداخت تکراری
    public Guid RequestId { get; init; }
}
