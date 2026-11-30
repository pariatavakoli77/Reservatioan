using Microsoft.AspNetCore.Mvc;
using Reservatioan.MySharedPresentation.Extentions;
using ReservatioanWebApplication.MyApplication.Dtos.Auth;
using ReservatioanWebApplication.MyApplication.Interfaces;

namespace ReservatioanWebApplication.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]/[action]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost]
    public async Task<IActionResult> RequestOtp(
        [FromBody] RequestOtpRequest request)
    {
        var result = await _authService.RequestOtp(request);

        return result.ToActionResult(this);
    }

    [HttpPost]
    public async Task<IActionResult> VerifyOtp(
        [FromBody] VerifyOtpRequest request)
    {
        var result = await _authService.VerifyOtp(request);

        return result.ToActionResult(this);
    }

    [HttpPost]
    public async Task<IActionResult> RegisterPatient(
        [FromBody] RegisterPatientRequest request)
    {
        var result = await _authService.RegisterPatient(request);

        return result.ToActionResult(this);
    }

    [HttpPost]
    public async Task<IActionResult> RegisterDoctor(
        [FromBody] RegisterDoctorRequest request)
    {
        var result = await _authService.RegisterDoctor(request);

        return result.ToActionResult(this);
    }

    [HttpPost]
    public async Task<IActionResult> AdminLogin(
        [FromBody] AdminLoginRequest request)
    {
        var result = await _authService.AdminLogin(request);

        return result.ToActionResult(this);
    }
}