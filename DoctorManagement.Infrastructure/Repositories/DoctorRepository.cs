using DoctorManagement.Application.Interfaces;
using DoctorManagement.Domain.Entities;
using DoctorManagement.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DoctorManagement.Infrastructure.Repositories;

public sealed class DoctorRepository : IDoctorRepository
{
    private readonly DoctorManagementDbContext _context;

    public DoctorRepository(DoctorManagementDbContext context)
    {
        _context = context;
    }

    public async Task<Doctor?> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Doctors
            .Include(d => d.WorkingHours)
            .FirstOrDefaultAsync(
                d => d.UserId == userId,
                cancellationToken);
    }

    public async Task<Doctor?> GetByMedicalCodeAsync(
        string medicalCode,
        CancellationToken cancellationToken = default)
    {
        return await _context.Doctors
            .FirstOrDefaultAsync(
                d => d.MedicalCode == medicalCode,
                cancellationToken);
    }

    public void Add(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
