
using DoctorManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoctorManagement.Infrastructure.Persistence.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .ValueGeneratedNever();

        builder.Property(d => d.UserId)
            .IsRequired();

        builder.HasIndex(d => d.UserId)
            .IsUnique();

        builder.Property(d => d.MedicalCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(d => d.MedicalCode)
            .IsUnique();

        builder.Property(d => d.ConsultationFee)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.AppointmentDuration)
            .IsRequired();

        builder.Property(d => d.Specialty)
            .IsRequired();

        builder.Property(d => d.License)
            .IsRequired();

        builder.Property(d => d.VerificationStatus)
            .IsRequired();

        builder.Property(d => d.RejectionReason)
            .HasMaxLength(1000);

        builder.Property(d => d.CreatedAtUtc)
            .IsRequired();

        builder.Property(d => d.UpdatedAtUtc)
            .IsRequired();

        // DoctorAddress: Owned Entity
        builder.OwnsOne(d => d.Address, address =>
        {
            address.Property(a => a.Province)
                .HasMaxLength(100)
                .IsRequired();

            address.Property(a => a.LocalArea)
                .HasMaxLength(100)
                .IsRequired();

            address.Property(a => a.Street)
                .HasMaxLength(250)
                .IsRequired();

            address.Property(a => a.BuildingNumber)
                .HasMaxLength(30)
                .IsRequired();

            address.Property(a => a.PostalCode)
                .HasMaxLength(20)
                .IsRequired();

            address.Property(a => a.PhoneNumber1)
                .HasMaxLength(20);

            address.Property(a => a.PhoneNumber2)
                .HasMaxLength(20);
        });

        builder.Navigation(d => d.WorkingHours)
    .HasField("_workingHours")
    .UsePropertyAccessMode(PropertyAccessMode.Field);

        // DoctorWorkingHours: Owned Collection
        builder.OwnsMany(d => d.WorkingHours, workingHours =>
        {
            workingHours.ToTable("DoctorWorkingHours");

            workingHours.WithOwner()
                .HasForeignKey("DoctorId");

            workingHours.Property<int>("Id")
                .ValueGeneratedOnAdd();

            workingHours.HasKey("Id");

            workingHours.Property(w => w.Day)
                .IsRequired();

            workingHours.Property(w => w.StartTime)
                .IsRequired();

            workingHours.Property(w => w.EndTime)
                .IsRequired();

            workingHours.HasIndex("DoctorId","Day")
                .IsUnique();
        });

        builder.Navigation(d => d.WorkingHours)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
