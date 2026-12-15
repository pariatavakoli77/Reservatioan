namespace AppointmentManagement.Application.Features.Appointments.CreateAppointmentSchedule;

public class DailyWorkingHours
{
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}