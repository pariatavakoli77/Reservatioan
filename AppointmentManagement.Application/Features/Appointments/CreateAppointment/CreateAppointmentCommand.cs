namespace AppointmentManagement.Application.Features.Appointments.CreateAppointment;

public sealed record CreateAppointmentCommand
{
    public Guid DoctorId { get; init; }

    public DateTimeOffset StartsAtUtc { get; init; }

    public DateTimeOffset EndsAtUtc { get; init; }

    public decimal RegularPrice { get; init; }
}