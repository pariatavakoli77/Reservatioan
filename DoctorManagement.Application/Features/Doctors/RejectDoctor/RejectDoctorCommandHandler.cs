
using DoctorManagement.Application.Common;
using DoctorManagement.Application.Interfaces;

namespace DoctorManagement.Application.Features.Doctors.RejectDoctor;

public sealed class RejectDoctorCommandHandler
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IUserAccessService _userAccessService;

    public RejectDoctorCommandHandler(
        IDoctorRepository doctorRepository,
        IUserAccessService userAccessService)
    {
        _doctorRepository = doctorRepository;
        _userAccessService = userAccessService;
    }

    public async Task<Result> HandleAsync(
        RejectDoctorCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.AdminUserId == Guid.Empty ||
            command.DoctorUserId == Guid.Empty)
        {
            return Result.Failure("Invalid user ID.");
        }

        if (string.IsNullOrWhiteSpace(command.Reason))
            return Result.Failure("Rejection reason is required.");

        var isAdmin = await _userAccessService.IsAdminAsync(
            command.AdminUserId, cancellationToken);

        if (!isAdmin)
            return Result.Failure("Only admins can reject doctors.");

        var doctor = await _doctorRepository.GetByUserIdAsync(
            command.DoctorUserId, cancellationToken);

        if (doctor is null)
            return Result.Failure("Doctor profile was not found.");

        try
        {
            doctor.Reject(command.Reason);

            await _doctorRepository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
