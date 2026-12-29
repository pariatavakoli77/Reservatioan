
using IdentityAccessManagement.Application.Models;

namespace IdentityAccessManagement.Application.Interfaces;

public interface IUserAccountService
{
    Task<UserAccountInfo?> GetByPhoneNumberAsync(
        string phoneNumber,
        CancellationToken cancellationToken = default);

    Task<UserAccountInfo?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
