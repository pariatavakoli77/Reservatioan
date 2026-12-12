using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastucture.Persistence.Configurations;

public class AppointmentConfiguration
    : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        // Table
        builder.ToTable("Appointments");

        // Primary Key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.DoctorId)
            .IsRequired();

        builder.Property(x => x.StartsAtUtc)
            .IsRequired();

        builder.Property(x => x.EndsAtUtc)
            .IsRequired();

        builder.Property(x => x.RegularPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        // Reservations relationship
        builder.HasMany(x => x.Reservations)
            .WithOne()
            .HasForeignKey(x => x.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Backing field
        builder.Navigation(x => x.Reservations)
            .HasField("_reservations")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Ignore calculated properties
        builder.Ignore(x => x.ActiveReservation);
        builder.Ignore(x => x.CurrentPrice);
    }
}
