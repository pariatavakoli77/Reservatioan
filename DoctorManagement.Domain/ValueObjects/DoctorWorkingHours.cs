
namespace DoctorManagement.Domain.ValueObjects;

public sealed record DoctorWorkingHours
{
    public DayOfWeek Day { get; }
    public TimeOnly StartTime { get; }
    public TimeOnly EndTime { get; }

    public DoctorWorkingHours(
        DayOfWeek day,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        if (startTime >= endTime)
        {
            throw new ArgumentException(
                "Start time must be earlier than end time.");
        }

        Day = day;
        StartTime = startTime;
        EndTime = endTime;
    }
}
