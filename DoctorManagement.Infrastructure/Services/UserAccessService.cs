
using DoctorManagement.Application.Interfaces;
using IdentityAccessManagement.Application.Interfaces;

namespace DoctorManagement.Infrastructure.Services;

public sealed class UserAccessService : IUserAccessService
{
    private readonly IUserRoleChecker _userRoleChecker;

    public UserAccessService(IUserRoleChecker userRoleChecker)
    {
        _userRoleChecker = userRoleChecker;
    }

    public Task<bool> IsDoctorAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return _userRoleChecker.IsInRoleAsync(
            userId, "Doctor", cancellationToken);
    }

    public Task<bool> IsAdminAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return _userRoleChecker.IsInRoleAsync(
            userId, "Admin", cancellationToken);
    }
}
