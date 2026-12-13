
using DoctorManagement.Application.Common;
using DoctorManagement.Application.Interfaces;
using DoctorManagement.Domain.Entities;

namespace DoctorManagement.Application.Features.Doctors.RegisterDoctor;

public sealed class RegisterDoctorCommandHandler
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IUserAccessService _userAccessService;

    public RegisterDoctorCommandHandler(
        IDoctorRepository doctorRepository,
        IUserAccessService userAccessService)
    {
        _doctorRepository = doctorRepository;
        _userAccessService = userAccessService;
    }

    public async Task<Result<Guid>> HandleAsync(
        RegisterDoctorCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.UserId == Guid.Empty)
        {
            return Result<Guid>.Failure(
                "UserId is required.");
        }

        var isDoctor = await _userAccessService.IsDoctorAsync(
            command.UserId,
            cancellationToken);

        if (!isDoctor)
        {
            return Result<Guid>.Failure(
                "The user does not have the Doctor role.");
        }

        var existingDoctor = await _doctorRepository.GetByUserIdAsync(
            command.UserId,
            cancellationToken);

        if (existingDoctor is not null)
        {
            return Result<Guid>.Failure(
                "A doctor profile already exists for this user.");
        }

        var doctorWithSameMedicalCode =
            await _doctorRepository.GetByMedicalCodeAsync(
                command.MedicalCode,
                cancellationToken);

        if (doctorWithSameMedicalCode is not null)
        {
            return Result<Guid>.Failure(
                "Medical code already exists.");
        }

        var doctor = new Doctor(
            command.UserId,
            command.MedicalCode,
            command.ConsultationFee,
            command.AppointmentDuration,
            command.Address,
            command.Specialty,
            command.License,
            command.WorkingHours);

        _doctorRepository.Add(doctor);

        await _doctorRepository.SaveChangesAsync(
            cancellationToken);

        return Result<Guid>.Success(doctor.Id);
    }
}
