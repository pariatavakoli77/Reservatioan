using AppointmentManagement.Domain.Enums;

namespace AppointmentManagement.Application.Features.Appointments.Commands.CreateAppointmentSchedule;

public class CreateAppointmentScheduleCommand
{
    public Guid DoctorId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string TimeZoneId { get; set; } = string.Empty;
    public AppointmentDuration Duration { get; set; }
    public decimal RegularPrice { get; set; }
    public List<DailyWorkingHours> WorkingHours { get; set; } = new();
}