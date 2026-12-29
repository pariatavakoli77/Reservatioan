
using IdentityAccessManagement.Application.Interfaces;
using IdentityAccessManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace IdentityAccessManagement.Infrastructure.Services;

public sealed class UserRoleChecker : IUserRoleChecker
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRoleChecker(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> IsInRoleAsync(
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return false;

        cancellationToken.ThrowIfCancellationRequested();

        return await _userManager.IsInRoleAsync(user, role);
    }
}
