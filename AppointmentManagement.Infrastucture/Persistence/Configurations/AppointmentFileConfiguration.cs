using AppointmentManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppointmentManagement.Infrastucture.Persistence.Configurations;

public class AppointmentFileConfiguration
    : IEntityTypeConfiguration<AppointmentFile>
{
    public void Configure(
        EntityTypeBuilder<AppointmentFile> builder)
    {
        builder.ToTable("AppointmentFiles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReservationId)
            .IsRequired();

        builder.Property(x => x.FileName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.FilePath)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.FileType)
            .HasMaxLength(100)
            .IsRequired();
    }
}
