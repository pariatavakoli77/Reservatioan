
using IdentityAccessManagement.Domain.Entities;
using IdentityAccessManagement.Domain.Enums;
using IdentityAccessManagement.Domain.ValueObjects;

namespace IdentityAccessManagement.Application.Interfaces;

public interface IOtpChallengeRepository
{
    Task<OtpChallenge?> GetLatestPendingAsync(
        PhoneNumber phoneNumber,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default);

    Task<bool> HasRecentChallengeAsync(
        PhoneNumber phoneNumber,
        OtpPurpose purpose,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        OtpChallenge challenge,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        OtpChallenge challenge,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
