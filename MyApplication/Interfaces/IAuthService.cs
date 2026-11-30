using ReservatioanWebApplication.MyApplication.Dtos.Auth;
using ReservatioanWebApplication.Wrapper;

namespace ReservatioanWebApplication.MyApplication.Interfaces;

public interface IAuthService
{
    Task<Result<RequestOtpResponse>> RequestOtp(
        RequestOtpRequest request);

    Task<Result<VerifyOtpResponse>> VerifyOtp(
        VerifyOtpRequest request);

    Task<Result<AuthResponse>> RegisterPatient(
        RegisterPatientRequest request);

    Task<Result<AuthResponse>> RegisterDoctor(
        RegisterDoctorRequest request);

    Task<Result<AuthResponse>> AdminLogin(
        AdminLoginRequest request);
}