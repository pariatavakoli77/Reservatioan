
namespace AppointmentManagement.Application.Models;

public sealed record AppointmentPaymentResult(
    bool Succeeded,
    decimal Amount,
    string? PaymentReference,
    string? FailureReason);
