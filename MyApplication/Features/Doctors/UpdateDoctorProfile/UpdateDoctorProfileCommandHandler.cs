
using DoctorManagement.Application.Common;
using DoctorManagement.Application.Interfaces;

namespace DoctorManagement.Application.Features.Doctors.UpdateDoctorProfile;

public sealed class UpdateDoctorProfileCommandHandler
{
    private readonly IDoctorRepository _doctorRepository;

    public UpdateDoctorProfileCommandHandler(
        IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<Result> HandleAsync(
        UpdateDoctorProfileCommand command,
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
            doctor.UpdateSpecialty(command.Specialty);

            doctor.UpdateLicense(command.License);

            doctor.UpdateConsultationFee(
                command.ConsultationFee);

            doctor.UpdateAppointmentDuration(
                command.AppointmentDuration);

            doctor.UpdateAddress(command.Address);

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
