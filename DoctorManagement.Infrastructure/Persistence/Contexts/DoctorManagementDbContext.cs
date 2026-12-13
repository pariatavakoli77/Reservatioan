
using DoctorManagement.Domain.Entities;
using DoctorManagement.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DoctorManagement.Infrastructure.Persistence.Contexts;

public class DoctorManagementDbContext : DbContext
{
    public DoctorManagementDbContext(
        DbContextOptions<DoctorManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<Doctor> Doctors => Set<Doctor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new DoctorConfiguration());
    }
}
