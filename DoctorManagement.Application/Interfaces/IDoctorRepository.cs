
using DoctorManagement.Domain.Entities;

namespace DoctorManagement.Application.Interfaces;

public interface IDoctorRepository
{
    Task<Doctor?> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<Doctor?> GetByMedicalCodeAsync(
        string medicalCode,
        CancellationToken cancellationToken = default);

    void Add(Doctor doctor);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
