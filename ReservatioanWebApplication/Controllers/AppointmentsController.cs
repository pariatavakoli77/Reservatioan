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
    private readonly ReserveAppointmentCommandHandler _reserveAppointmentHandler;

    public AppointmentsController(
        ReserveAppointmentCommandHandler reserveAppointmentHandler)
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

        // PaidAmount must come from a verified payment result.
        // Do not accept it directly from the client.

        return StatusCode(
            StatusCodes.Status501NotImplemented,
            new
            {
                Message = "Payment verification has not been integrated yet."
            });
    }
}