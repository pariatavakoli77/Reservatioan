
using AppointmentManagement.Application.Abstractions.Payments;
using AppointmentManagement.Application.Models;

namespace AppointmentManagement.Infrastructure.Services.Payments;

public sealed class PaymentNotConfiguredService : IAppointmentPaymentService
{
    public Task<AppointmentPaymentResult> ChargeAsync(
        Guid patientId,
        Guid appointmentId,
        decimal amount,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            new AppointmentPaymentResult(
                false,
                0,
                null,
                "Payment provider has not been configured."));
    }

    public Task<AppointmentRefundResult> RefundAsync(
        Guid patientId,
        Guid appointmentId,
        decimal amount,
        string paymentReference,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(
            new AppointmentRefundResult(
                false,
                "Payment provider has not been configured."));
    }
}
