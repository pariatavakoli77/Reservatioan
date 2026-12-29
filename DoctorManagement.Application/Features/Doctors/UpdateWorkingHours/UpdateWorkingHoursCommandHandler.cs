
using DoctorManagement.Application.Common;
using DoctorManagement.Application.Interfaces;

namespace DoctorManagement.Application.Features.Doctors.UpdateWorkingHours;

public sealed class UpdateWorkingHoursCommandHandler
{
    private readonly IDoctorRepository _doctorRepository;

    public UpdateWorkingHoursCommandHandler(
        IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<Result> HandleAsync(
        UpdateWorkingHoursCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.UserId == Guid.Empty)
        {
            return Result.Failure(
                "UserId is required.");
        }

        var doctor = await _doctorRepository.GetByUserIdAsync(
            command.UserId,
            cancellationToken);

        if (doctor is null)
        {
            return Result.Failure(
                "Doctor profile was not found.");
        }

        try
        {
            doctor.UpdateWorkingHours(command.WorkingHours);

            await _doctorRepository.SaveChangesAsync(
                cancellationToken);

            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(ex.Message);
        }
    }
}
