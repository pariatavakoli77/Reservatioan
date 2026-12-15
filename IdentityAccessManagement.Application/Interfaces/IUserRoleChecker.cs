
namespace IdentityAccessManagement.Application.Interfaces;

public interface IUserRoleChecker
{
    Task<bool> IsInRoleAsync(
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);
}
