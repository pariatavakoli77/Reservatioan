
using DoctorManagement.Application.Common;
using DoctorManagement.Application.Interfaces;

namespace DoctorManagement.Application.Features.Doctors.VerifyDoctor;

public sealed class VerifyDoctorCommandHandler
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IUserAccessService _userAccessService;

    public VerifyDoctorCommandHandler(
        IDoctorRepository doctorRepository,
        IUserAccessService userAccessService)
    {
        _doctorRepository = doctorRepository;
        _userAccessService = userAccessService;
    }

    public async Task<Result> HandleAsync(
        VerifyDoctorCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.AdminUserId == Guid.Empty ||
            command.DoctorUserId == Guid.Empty)
        {
            return Result.Failure("Invalid user ID.");
        }

        var isAdmin = await _userAccessService.IsAdminAsync(
            command.AdminUserId, cancellationToken);

        if (!isAdmin)
            return Result.Failure("Only admins can verify doctors.");

        var doctor = await _doctorRepository.GetByUserIdAsync(
            command.DoctorUserId, cancellationToken);

        if (doctor is null)
            return Result.Failure("Doctor profile was not found.");

        try
        {
            doctor.Verify();

            await _doctorRepository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
