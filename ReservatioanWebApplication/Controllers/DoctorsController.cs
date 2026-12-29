using Asp.Versioning;
using DoctorManagement.Application.Features.Doctors.RegisterDoctor;
using DoctorManagement.Application.Features.Doctors.UpdateDoctorProfile;
using DoctorManagement.Application.Features.Doctors.UpdateWorkingHours;
using DoctorManagement.Application.Features.Doctors.VerifyDoctor;
using DoctorManagement.Application.Features.Doctors.RejectDoctor;
using DoctorManagement.Application.Features.Doctors.SuspendDoctor;
using DoctorManagement.Application.Features.Doctors.ReactivateDoctor;
using DoctorManagement.Application.Features.Doctors.ResubmitDoctorForVerification;
using Microsoft.AspNetCore.Mvc;
using ReservatioanWebApplication.Contracts.Doctors;

namespace ReservatioanWebApplication.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class DoctorsController : ControllerBase
{
    private readonly RegisterDoctorCommandHandler _registerDoctorHandler;
    private readonly UpdateDoctorProfileCommandHandler _updateProfileHandler;
    private readonly UpdateWorkingHoursCommandHandler _updateWorkingHoursHandler;
    private readonly VerifyDoctorCommandHandler _verifyDoctorHandler;
    private readonly RejectDoctorCommandHandler _rejectDoctorHandler;
    private readonly SuspendDoctorCommandHandler _suspendDoctorHandler;
    private readonly ReactivateDoctorCommandHandler _reactivateDoctorHandler;
    private readonly ResubmitDoctorForVerificationCommandHandler _resubmitHandler;

    public DoctorsController(
        RegisterDoctorCommandHandler registerDoctorHandler,
        UpdateDoctorProfileCommandHandler updateProfileHandler,
        UpdateWorkingHoursCommandHandler updateWorkingHoursHandler,
        VerifyDoctorCommandHandler verifyDoctorHandler,
        RejectDoctorCommandHandler rejectDoctorHandler,
        SuspendDoctorCommandHandler suspendDoctorHandler,
        ReactivateDoctorCommandHandler reactivateDoctorHandler,
        ResubmitDoctorForVerificationCommandHandler resubmitHandler)
    {
        _registerDoctorHandler = registerDoctorHandler;
        _updateProfileHandler = updateProfileHandler;
        _updateWorkingHoursHandler = updateWorkingHoursHandler;
        _verifyDoctorHandler = verifyDoctorHandler;
        _rejectDoctorHandler = rejectDoctorHandler;
        _suspendDoctorHandler = suspendDoctorHandler;
        _reactivateDoctorHandler = reactivateDoctorHandler;
        _resubmitHandler = resubmitHandler;
    }

    // POST: api/v1/doctors
    [HttpPost]
    public async Task<IActionResult> RegisterDoctor(
        [FromBody] RegisterDoctorRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RegisterDoctorCommand
        {
            UserId = GetCurrentUserId(),
            MedicalCode = request.MedicalCode,
            ConsultationFee = request.ConsultationFee,
            AppointmentDuration = request.AppointmentDuration,
            Address = request.Address,
            Specialty = request.Specialty,
            License = request.License,
            WorkingHours = request.WorkingHours
        };

        var result = await _registerDoctorHandler.HandleAsync(
            command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return StatusCode(201, new { doctorId = result.Value });
    }

    // PUT: api/v1/doctors/me/profile
    [HttpPut("me/profile")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateDoctorProfileRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateDoctorProfileCommand
        {
            UserId = GetCurrentUserId(),
            Specialty = request.Specialty,
            License = request.License,
            ConsultationFee = request.ConsultationFee,
            AppointmentDuration = request.AppointmentDuration,
            Address = request.Address
        };

        var result = await _updateProfileHandler.HandleAsync(
            command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    // PUT: api/v1/doctors/me/working-hours
    [HttpPut("me/working-hours")]
    public async Task<IActionResult> UpdateWorkingHours(
        [FromBody] UpdateWorkingHoursRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateWorkingHoursCommand
        {
            UserId = GetCurrentUserId(),
            WorkingHours = request.WorkingHours
        };

        var result = await _updateWorkingHoursHandler.HandleAsync(
            command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    // PATCH: api/v1/doctors/{doctorUserId}/verification
    [HttpPatch("{doctorUserId:guid}/verification")]
    public async Task<IActionResult> VerifyDoctor(
        Guid doctorUserId,
        CancellationToken cancellationToken)
    {
        var command = new VerifyDoctorCommand
        {
            AdminUserId = GetCurrentUserId(),
            DoctorUserId = doctorUserId
        };

        var result = await _verifyDoctorHandler.HandleAsync(
            command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    // PATCH: api/v1/doctors/{doctorUserId}/rejection
    [HttpPatch("{doctorUserId:guid}/rejection")]
    public async Task<IActionResult> RejectDoctor(
        Guid doctorUserId,
        [FromBody] RejectDoctorRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RejectDoctorCommand
        {
            AdminUserId = GetCurrentUserId(),
            DoctorUserId = doctorUserId,
            Reason = request.Reason
        };

        var result = await _rejectDoctorHandler.HandleAsync(
            command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    // PATCH: api/v1/doctors/{doctorUserId}/suspension
    [HttpPatch("{doctorUserId:guid}/suspension")]
    public async Task<IActionResult> SuspendDoctor(
        Guid doctorUserId,
        CancellationToken cancellationToken)
    {
        var command = new SuspendDoctorCommand
        {
            AdminUserId = GetCurrentUserId(),
            DoctorUserId = doctorUserId
        };

        var result = await _suspendDoctorHandler.HandleAsync(
            command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    // PATCH: api/v1/doctors/{doctorUserId}/reactivation
    [HttpPatch("{doctorUserId:guid}/reactivation")]
    public async Task<IActionResult> ReactivateDoctor(
        Guid doctorUserId,
        CancellationToken cancellationToken)
    {
        var command = new ReactivateDoctorCommand
        {
            AdminUserId = GetCurrentUserId(),
            DoctorUserId = doctorUserId
        };

        var result = await _reactivateDoctorHandler.HandleAsync(
            command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    // POST: api/v1/doctors/me/resubmission
    [HttpPost("me/resubmission")]
    public async Task<IActionResult> ResubmitForVerification(
        CancellationToken cancellationToken)
    {
        var command = new ResubmitDoctorForVerificationCommand
        {
            UserId = GetCurrentUserId()
        };

        var result = await _resubmitHandler.HandleAsync(
            command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    // Temporary placeholder until JWT Authentication is configured.
    private Guid GetCurrentUserId()
    {
        return Guid.Empty;
    }
}