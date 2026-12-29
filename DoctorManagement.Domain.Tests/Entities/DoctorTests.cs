using DoctorManagement.Domain.Entities;
using DoctorManagement.Domain.Enums;
using DoctorManagement.Domain.ValueObjects;

namespace DoctorManagement.Domain.Tests.Entities;

public class DoctorTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateDoctor()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = new DoctorAddress(
            "Tehran",
            "Sadeghieh",
            "Azadi Street",
            "12",
            "1234567890");
        var workingHours = new List<DoctorWorkingHours>
        {
            new(DayOfWeek.Saturday, new TimeOnly(9, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Sunday, new TimeOnly(9, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Wednesday, new TimeOnly(9, 0), new TimeOnly(17, 0))
        };
        // Act


        var doctor = new Doctor(
            userId,
            "12345",
            500000,
            AppointmentDuration.ThirtyMinutes,
            address,
            DoctorSpecialty.Cardiologist,
            DoctorLicense.Specialist,
            workingHours
        );

        // Assert
        Assert.NotEqual(Guid.Empty, doctor.Id);
        Assert.Equal(userId, doctor.UserId);
        Assert.Equal("12345", doctor.MedicalCode);
        Assert.Equal(500000, doctor.ConsultationFee);
        Assert.Equal(AppointmentDuration.ThirtyMinutes, doctor.AppointmentDuration);
        Assert.Equal(address, doctor.Address);
        Assert.Equal(
            DoctorVerificationStatus.PendingVerification,
            doctor.VerificationStatus);
    }

    [Fact]
    public void Constructor_WithEmptyUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var address = new DoctorAddress(
            "Tehran",
            "Sadeghieh",
            "Azadi Street",
            "12",
            "1234567890");
        var workingHours = new List<DoctorWorkingHours>
        {
            new(DayOfWeek.Saturday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Sunday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Monday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Tuesday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Wednesday, new TimeOnly(10, 0), new TimeOnly(17, 0))
        };
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Doctor(
                Guid.Empty,
                "12345",
                500000,
                AppointmentDuration.ThirtyMinutes,
                address,
                DoctorSpecialty.Cardiologist,
                DoctorLicense.Specialist,
                workingHours));
    }

    [Fact]
    public void Constructor_WithEmptyMedicalCode_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var address = new DoctorAddress(
            "Tehran",
            "Sadeghieh",
            "Azadi Street",
            "12",
            "1234567890");
        var workingHours = new List<DoctorWorkingHours>
        {
            new(DayOfWeek.Saturday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Sunday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Monday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Tuesday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Wednesday, new TimeOnly(10, 0), new TimeOnly(17, 0))
        };
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Doctor(
                userId,
                "   ",
                500000,
                AppointmentDuration.ThirtyMinutes,
                address,
                DoctorSpecialty.Cardiologist,
                DoctorLicense.Specialist,
                workingHours));
    }

        [Fact]
    public void Constructor_WithZeroConsultationFee_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var address = new DoctorAddress(
            "Tehran",
            "Sadeghieh",
            "Azadi Street",
            "12",
            "1234567890");
        var workingHours = new List<DoctorWorkingHours>
        {
            new(DayOfWeek.Saturday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Sunday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Monday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Tuesday, new TimeOnly(10, 0), new TimeOnly(17, 0)),
            new(DayOfWeek.Wednesday, new TimeOnly(10, 0), new TimeOnly(17, 0))
        };
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Doctor(
                userId,
                "12345",
                0,
                AppointmentDuration.ThirtyMinutes,
                address,
                DoctorSpecialty.Cardiologist,
                DoctorLicense.Specialist,
                workingHours));
    }
}