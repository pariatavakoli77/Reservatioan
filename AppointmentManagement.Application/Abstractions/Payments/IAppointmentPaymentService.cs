
using AppointmentManagement.Application.Models;

namespace AppointmentManagement.Application.Abstractions.Payments;

public interface IAppointmentPaymentService
{
    Task<AppointmentPaymentResult> ChargeAsync(
        Guid patientId,
        Guid appointmentId,
        decimal amount,
        string idempotencyKey,
        CancellationToken cancellationToken);

    Task<AppointmentRefundResult> RefundAsync(
        Guid patientId,
        Guid appointmentId,
        decimal amount,
        string paymentReference,
        string idempotencyKey,
        CancellationToken cancellationToken);
}
