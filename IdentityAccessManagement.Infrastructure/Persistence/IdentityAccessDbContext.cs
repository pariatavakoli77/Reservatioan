using IdentityAccessManagement.Domain.Entities;
using IdentityAccessManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityAccessManagement.Infrastructure.Persistence;

public class IdentityAccessDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public IdentityAccessDbContext(
        DbContextOptions<IdentityAccessDbContext> options)
        : base(options)
    {
    }

    public DbSet<OtpChallenge> OtpChallenges => Set<OtpChallenge>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FirstName)
                .HasMaxLength(100);

            entity.Property(x => x.LastName)
                .HasMaxLength(100);

            entity.Property(x => x.NationalCode)
                .HasMaxLength(20);

            entity.HasIndex(x => x.NationalCode)
                .IsUnique()
                .HasFilter("[NationalCode] IS NOT NULL");

            entity.HasIndex(x => x.PhoneNumber)
                .IsUnique()
                .HasFilter("[PhoneNumber] IS NOT NULL");
        });

        builder.Entity<OtpChallenge>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.PhoneNumber)
                .HasConversion(
                    phone => phone.Value,
                    value => new IdentityAccessManagement.Domain.ValueObjects.PhoneNumber(value))
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.CodeHash)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.Purpose)
                .IsRequired();

            entity.Property(x => x.Status)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.PhoneNumber,
                x.Purpose,
                x.Status,
                x.CreatedAtUtc
            });
        });
    }
}