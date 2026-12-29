
namespace AppointmentManagement.Application.Models;

public sealed record AppointmentRefundResult(
    bool Succeeded,
    string? FailureReason);
