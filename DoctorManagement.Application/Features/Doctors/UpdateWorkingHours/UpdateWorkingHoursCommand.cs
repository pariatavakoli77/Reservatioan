
using DoctorManagement.Domain.ValueObjects;

namespace DoctorManagement.Application.Features.Doctors.UpdateWorkingHours;

public sealed record UpdateWorkingHoursCommand
{
    public Guid UserId { get; init; }

    public IReadOnlyCollection<DoctorWorkingHours> WorkingHours
    { get; init; } = Array.Empty<DoctorWorkingHours>();
}
