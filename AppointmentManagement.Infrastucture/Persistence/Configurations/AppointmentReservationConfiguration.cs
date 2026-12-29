using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastucture.Persistence.Configurations;

public class AppointmentReservationConfiguration
    : IEntityTypeConfiguration<AppointmentReservation>
{
    public void Configure(
        EntityTypeBuilder<AppointmentReservation> builder)
    {
        builder.ToTable("AppointmentReservations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AppointmentId)
            .IsRequired();

        builder.Property(x => x.PatientId)
            .IsRequired();

        builder.Property(x => x.PaidAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.RefundAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.ReservedAtUtc)
            .IsRequired();

        builder.Property(x => x.ClosedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.HasMany(x => x.Files)
            .WithOne()
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Files)
            .HasField("_files")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
