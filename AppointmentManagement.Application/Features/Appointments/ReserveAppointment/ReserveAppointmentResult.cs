
namespace AppointmentManagement.Application.Features.Appointments.ReserveAppointment;

public sealed record ReserveAppointmentResult(
    bool Succeeded,
    string? ErrorCode,
    string? Message,
    Guid? ReservationId,
    decimal? PaidAmount,
    bool? RefundSucceeded)
{
    public static ReserveAppointmentResult Success(
        Guid reservationId,
        decimal paidAmount)
    {
        return new ReserveAppointmentResult(
            true,
            null,
            "Appointment reserved successfully.",
            reservationId,
            paidAmount,
            null);
    }

    public static ReserveAppointmentResult Failure(
        string errorCode,
        string message,
        bool? refundSucceeded = null)
    {
        return new ReserveAppointmentResult(
            false,
            errorCode,
            message,
            null,
            null,
            refundSucceeded);
    }
}
