
using AppointmentManagement.Application.Abstractions.Persistence;
using AppointmentManagement.Domain.Entities;
using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Features.Appointments.Commands.CreateAppointmentSchedule;

public class CreateAppointmentScheduleHandler
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly TimeProvider _timeProvider;

    public CreateAppointmentScheduleHandler(
        IAppointmentRepository appointmentRepository,
        TimeProvider timeProvider)
    {
        _appointmentRepository = appointmentRepository;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyCollection<Appointment>> HandleAsync(
        CreateAppointmentScheduleCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate input
        if (command.DoctorId == Guid.Empty)
            throw new ArgumentException("Doctor ID is required.");

        if (command.StartDate > command.EndDate)
            throw new ArgumentException("Start date must be before end date.");

        if (command.RegularPrice <= 0)
            throw new ArgumentException("Regular price must be greater than zero.");

        if (!Enum.IsDefined(typeof(AppointmentDuration), command.Duration))
            throw new ArgumentException("Invalid appointment duration.");

        if (string.IsNullOrWhiteSpace(command.TimeZoneId))
            throw new ArgumentException("Time zone ID is required.");

        if (command.WorkingHours is null || command.WorkingHours.Count == 0)
            throw new ArgumentException("Working hours are required.");

        // 2. Validate working hours
        if (command.WorkingHours
            .GroupBy(x => x.DayOfWeek)
            .Any(x => x.Count() > 1))
        {
            throw new ArgumentException(
                "Each day of the week can only be defined once.");
        }

        foreach (var workingHour in command.WorkingHours)
        {
            if (workingHour.StartTime >= workingHour.EndTime)
            {
                throw new ArgumentException(
                    $"Invalid working hours for {workingHour.DayOfWeek}.");
            }
        }

        // 3. Get clinic time zone
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
            command.TimeZoneId);

        var nowUtc = _timeProvider.GetUtcNow();

        var generatedAppointments = new List<Appointment>();

        // 4. Generate appointments
        for (var date = command.StartDate;
             date <= command.EndDate;
             date = date.AddDays(1))
        {
            var dailySchedule = command.WorkingHours
                .FirstOrDefault(x => x.DayOfWeek == date.DayOfWeek);

            if (dailySchedule is null)
                continue;

            var localStart = date.ToDateTime(
                dailySchedule.StartTime,
                DateTimeKind.Unspecified);

            var localEnd = date.ToDateTime(
                dailySchedule.EndTime,
                DateTimeKind.Unspecified);

            while (localStart.AddMinutes((int)command.Duration) <= localEnd)
            {
                var localAppointmentEnd = localStart.AddMinutes(
                    (int)command.Duration);

                var startsAtUtc = ConvertToUtc(localStart, timeZone);
                var endsAtUtc = ConvertToUtc(localAppointmentEnd, timeZone);

                // Ignore appointments that have already started.
                if (startsAtUtc > nowUtc)
                {
                    var appointment = new Appointment(
                        command.DoctorId,
                        startsAtUtc,
                        endsAtUtc,
                        command.RegularPrice,
                        nowUtc);

                    generatedAppointments.Add(appointment);
                }

                localStart = localAppointmentEnd;
            }
        }

        if (generatedAppointments.Count == 0)
        {
            throw new InvalidOperationException(
                "No future appointments could be generated.");
        }

        // 5. Get existing appointments in the generated date range
        var rangeStartUtc = generatedAppointments.Min(x => x.StartsAtUtc);
        var rangeEndUtc = generatedAppointments.Max(x => x.EndsAtUtc);

        var existingAppointments =
            await _appointmentRepository.GetByDoctorAndDateRangeAsync(
                command.DoctorId,
                rangeStartUtc,
                rangeEndUtc,
                cancellationToken);

        // 6. Check for overlapping appointments
        foreach (var newAppointment in generatedAppointments)
        {
            bool hasOverlap = existingAppointments.Any(existing =>
                existing.StartsAtUtc < newAppointment.EndsAtUtc &&
                existing.EndsAtUtc > newAppointment.StartsAtUtc);

            if (hasOverlap)
            {
                throw new InvalidOperationException(
                    "The doctor already has an appointment in this time range.");
            }
        }

        // 7. Save generated appointments
        await _appointmentRepository.AddRangeAsync(
            generatedAppointments,
            cancellationToken);

        return generatedAppointments;
    }

    private static DateTimeOffset ConvertToUtc(
        DateTime localDateTime,
        TimeZoneInfo timeZone)
    {
        if (timeZone.IsInvalidTime(localDateTime))
        {
            throw new InvalidOperationException(
                "The selected local time does not exist because of a time zone transition.");
        }

        if (timeZone.IsAmbiguousTime(localDateTime))
        {
            throw new InvalidOperationException(
                "The selected local time is ambiguous because of a time zone transition.");
        }

        var utcDateTime = TimeZoneInfo.ConvertTimeToUtc(
            localDateTime,
            timeZone);

        return new DateTimeOffset(utcDateTime);
    }
}
