
using IdentityAccessManagement.Application.Interfaces;
using IdentityAccessManagement.Application.Models;
using IdentityAccessManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityAccessManagement.Infrastructure.Services;

public sealed class UserAccountService : IUserAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserAccountService(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserAccountInfo?> GetByPhoneNumberAsync(
        string phoneNumber,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(
                x => x.PhoneNumber == phoneNumber,
                cancellationToken);

        if (user is null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        return MapToInfo(user, roles);
    }

    public async Task<UserAccountInfo?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(
                x => x.Id == userId,
                cancellationToken);

        if (user is null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        return MapToInfo(user, roles);
    }

    private static UserAccountInfo MapToInfo(
        ApplicationUser user,
        IList<string> roles)
    {
        return new UserAccountInfo(
            user.Id,
            user.PhoneNumber ?? string.Empty,
            user.FirstName,
            user.LastName,
            roles.ToArray(),
            user.PhoneNumberConfirmed,
            user.AccountStatus ==
                IdentityAccessManagement.Domain.Enums.UserAccountStatus.Active);
    }
}
