
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;
using AppointmentManagement.Domain.Exceptions;
using Xunit;
namespace AppointmentManagement.Domain.Tests.Entities;

public class AppointmentTests
{
    [Fact]
    public void Constructor_ShouldCreateAvailableRegularAppointment()
    {
        // Arrange
        var now = new DateTimeOffset(
            2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

        var startsAt = now.AddDays(2);
        var endsAt = startsAt.AddMinutes(30);

        var doctorId = Guid.NewGuid();

        // Act
        var appointment = new Appointment(
            doctorId,
            startsAt,
            endsAt,
            1000m,
            now);

        // Assert
        Assert.Equal(doctorId, appointment.DoctorId);
        Assert.Equal(AppointmentStatus.Available, appointment.Status);
        Assert.Equal(AppointmentType.Regular, appointment.Type);
        Assert.Equal(1000m, appointment.CurrentPrice);
    }



    [Fact]
    public void Constructor_ShouldThrowException_WhenAppointmentIsInPast()
    {
        // Arrange
        var now = new DateTimeOffset(
            2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

        var startsAt = now.AddHours(-2);
        var endsAt = now.AddHours(-1);

        // Act
        var action = () => new Appointment(
            Guid.NewGuid(),
            startsAt,
            endsAt,
            1000m,
            now);

        // Assert
        Assert.Throws<DomainException>(action);
    }



    [Fact]
    public void Reserve_ShouldCreatePendingReservation()
    {
        // Arrange
        var now = new DateTimeOffset(
            2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

        var startsAt = now.AddDays(2);

        var appointment = new Appointment(
            Guid.NewGuid(),
            startsAt,
            startsAt.AddMinutes(30),
            1000m,
            now);

        var patientId = Guid.NewGuid();

        // Act
        var reservation = appointment.Reserve(
            patientId,
            1000m,
            now);

        // Assert
        Assert.Equal(patientId, reservation.PatientId);

        Assert.Equal(
            ReservationStatus.PendingDoctorApproval,
            reservation.Status);

        Assert.Equal(
            AppointmentStatus.Reserved,
            appointment.Status);

        Assert.Single(appointment.Reservations);
    }




    [Fact]
    public void Reserve_ShouldThrowException_WhenAppointmentIsNotAvailable()
    {
        // Arrange
        var now = new DateTimeOffset(
            2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

        var startsAt = now.AddDays(2);

        var appointment = new Appointment(
            Guid.NewGuid(),
            startsAt,
            startsAt.AddMinutes(30),
            1000m,
            now);

        appointment.Reserve(
            Guid.NewGuid(),
            1000m,
            now);

        // Act
        var action = () => appointment.Reserve(
            Guid.NewGuid(),
            1000m,
            now);

        // Assert
        Assert.Throws<DomainException>(action);
    }



    [Fact]
    public void Reserve_ShouldCreatePendingReservation_WhenDataIsValid()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;

        var appointment = new Appointment(
            Guid.NewGuid(),
            now.AddDays(2),
            now.AddDays(2).AddMinutes(30),
            100000,
            now);

        var patientId = Guid.NewGuid();

        // Act
        var reservation = appointment.Reserve(
            patientId,
            100000,
            now);

        // Assert
        Assert.NotNull(reservation);
        Assert.Equal(patientId, reservation.PatientId);
        Assert.Equal(ReservationStatus.PendingDoctorApproval, reservation.Status);
        Assert.Equal(AppointmentStatus.Reserved, appointment.Status);
    }

}
