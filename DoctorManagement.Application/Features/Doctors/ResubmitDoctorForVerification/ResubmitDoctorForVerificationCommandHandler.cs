
using DoctorManagement.Application.Common;
using DoctorManagement.Application.Interfaces;

namespace DoctorManagement.Application.Features.Doctors.ResubmitDoctorForVerification;

public sealed class ResubmitDoctorForVerificationCommandHandler
{
    private readonly IDoctorRepository _doctorRepository;

    public ResubmitDoctorForVerificationCommandHandler(
        IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<Result> HandleAsync(
        ResubmitDoctorForVerificationCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.UserId == Guid.Empty)
            return Result.Failure("UserId is required.");

        var doctor = await _doctorRepository.GetByUserIdAsync(
            command.UserId, cancellationToken);

        if (doctor is null)
            return Result.Failure("Doctor profile was not found.");

        try
        {
            doctor.ResubmitForVerification();

            await _doctorRepository.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
