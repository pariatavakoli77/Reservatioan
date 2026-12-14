
using System.Security.Claims;
using AppointmentManagement.Application.Features.Appointments.ReserveAppointment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ReservatioanWebApplication.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize]
public sealed class AppointmentsController : ControllerBase
{
    private readonly ReserveAppointmentHandler _reserveAppointmentHandler;

    public AppointmentsController(
        ReserveAppointmentHandler reserveAppointmentHandler)
    {
        _reserveAppointmentHandler = reserveAppointmentHandler;
    }

    [HttpPost("reservations")]
    public async Task<IActionResult> ReserveAppointment(
        [FromBody] ReserveAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var patientId) ||
            patientId == Guid.Empty)
        {
            return Unauthorized(new
            {
                Message = "The authenticated user's identifier is invalid."
            });
        }

        if (request.AppointmentId == Guid.Empty ||
            request.RequestId == Guid.Empty)
        {
            return BadRequest(new
            {
                Message = "AppointmentId and RequestId are required."
            });
        }

        var command = new ReserveAppointmentCommand
        {
            AppointmentId = request.AppointmentId,
            PatientId = patientId,
            RequestId = request.RequestId
        };

        var result = await _reserveAppointmentHandler.Handle(
            command,
            cancellationToken);

        if (result.Succeeded)
        {
            return Ok(result);
        }

        return result.ErrorCode switch
        {
            "AppointmentNotFound" =>
                NotFound(result),

            "AppointmentNotAvailable" or
            "ReservationConflict" =>
                Conflict(result),

            "PatientHasOverlappingAppointment" =>
                Conflict(result),

            "AppointmentTimeExpired" =>
                UnprocessableEntity(result),

            "PaymentFailed" =>
                StatusCode(402, result),

            "InvalidPaymentResult" or
            "ReservationFailed" =>
                StatusCode(500, result),

            "InvalidRequest" =>
                BadRequest(result),

            _ =>
                StatusCode(500, result)
        };
    }
}
