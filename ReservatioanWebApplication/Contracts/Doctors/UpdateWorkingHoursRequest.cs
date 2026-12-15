using DoctorManagement.Domain.ValueObjects;

public sealed record UpdateWorkingHoursRequest
{
    public IReadOnlyCollection<DoctorWorkingHours> WorkingHours { get; init; }
        = Array.Empty<DoctorWorkingHours>();
}