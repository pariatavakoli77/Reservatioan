
using AppointmentManagement.Application.Abstractions.Payments;
using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Application.Common.Exceptions;
using AppointmentManagement.Application.Features.Appointments.ReserveAppointment;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Features.Appointments.ReserveAppointment;

public sealed class ReserveAppointmentHandler
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IAppointmentPaymentService _paymentService;
    private readonly TimeProvider _timeProvider;

    public ReserveAppointmentHandler(
        IAppointmentRepository appointmentRepository,
        IAppointmentPaymentService paymentService,
        TimeProvider timeProvider)
    {
        _appointmentRepository = appointmentRepository;
        _paymentService = paymentService;
        _timeProvider = timeProvider;
    }

    public async Task<ReserveAppointmentResult> Handle(
        ReserveAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        if (command.AppointmentId == Guid.Empty ||
            command.PatientId == Guid.Empty ||
            command.RequestId == Guid.Empty)
        {
            return ReserveAppointmentResult.Failure(
                "InvalidRequest",
                "AppointmentId, PatientId and RequestId are required.");
        }

        var appointment =
            await _appointmentRepository.GetByIdWithReservationsAsync(
                command.AppointmentId,
                cancellationToken);

        if (appointment is null)
        {
            return ReserveAppointmentResult.Failure(
                "AppointmentNotFound",
                "The requested appointment was not found.");
        }

        var nowUtc = _timeProvider.GetUtcNow();

        if (appointment.Status != AppointmentStatus.Available)
        {
            return ReserveAppointmentResult.Failure(
                "AppointmentNotAvailable",
                "This appointment is not available.");
        }

        if (appointment.StartsAtUtc <= nowUtc)
        {
            return ReserveAppointmentResult.Failure(
                "AppointmentTimeExpired",
                "This appointment has already started or expired.");
        }

        var hasOverlap =
            await _appointmentRepository.HasActiveReservationOverlapAsync(
                command.PatientId,
                appointment.StartsAtUtc,
                appointment.EndsAtUtc,
                appointment.Id,
                cancellationToken);

        if (hasOverlap)
        {
            return ReserveAppointmentResult.Failure(
                "PatientHasOverlappingAppointment",
                "The patient already has an active appointment during this time.");
        }

        var amount = appointment.CurrentPrice;
        var idempotencyKey = command.RequestId.ToString("N");

        var paymentResult = await _paymentService.ChargeAsync(
            command.PatientId,
            appointment.Id,
            amount,
            idempotencyKey,
            cancellationToken);

        if (!paymentResult.Succeeded)
        {
            return ReserveAppointmentResult.Failure(
                "PaymentFailed",
                paymentResult.FailureReason ?? "Payment was unsuccessful.");
        }

        if (paymentResult.Amount != amount ||
            string.IsNullOrWhiteSpace(paymentResult.PaymentReference))
        {
            var refundSucceeded = false;

            if (!string.IsNullOrWhiteSpace(paymentResult.PaymentReference))
            {
                var refund = await _paymentService.RefundAsync(
                    command.PatientId,
                    appointment.Id,
                    paymentResult.Amount,
                    paymentResult.PaymentReference,
                    $"refund-{idempotencyKey}",
                    CancellationToken.None);

                refundSucceeded = refund.Succeeded;
            }

            return ReserveAppointmentResult.Failure(
                "InvalidPaymentResult",
                "The payment result did not match the appointment price.",
                refundSucceeded);
        }

        try
        {
            appointment.Reserve(
                command.PatientId,
                paymentResult.Amount,
                nowUtc);

            await _appointmentRepository.SaveChangesAsync(
                cancellationToken);

            var reservation = appointment.ActiveReservation;

            if (reservation is null)
            {
                throw new InvalidOperationException(
                    "The reservation was not created correctly.");
            }

            return ReserveAppointmentResult.Success(
                reservation.Id,
                paymentResult.Amount);
        }
        catch (Exception exception)
        {
            var refund = await _paymentService.RefundAsync(
                command.PatientId,
                appointment.Id,
                paymentResult.Amount,
                paymentResult.PaymentReference,
                $"refund-{idempotencyKey}",
                CancellationToken.None);

            if (exception is AppointmentConcurrencyException)
            {
                return ReserveAppointmentResult.Failure(
                    "ReservationConflict",
                    refund.Succeeded
                        ? "Another request reserved this appointment. Your payment was refunded."
                        : "Another request reserved this appointment. Your refund needs further processing.",
                    refund.Succeeded);
            }

            return ReserveAppointmentResult.Failure(
                "ReservationFailed",
                refund.Succeeded
                    ? "The reservation failed. Your payment was refunded."
                    : "The reservation failed. Your refund needs further processing.",
                refund.Succeeded);
        }
    }
}
