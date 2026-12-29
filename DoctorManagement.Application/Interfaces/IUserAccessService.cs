
namespace DoctorManagement.Application.Interfaces;

public interface IUserAccessService
{
    Task<bool> IsDoctorAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> IsAdminAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
