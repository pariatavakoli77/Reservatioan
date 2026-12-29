
using IdentityAccessManagement.Application.Interfaces;
using IdentityAccessManagement.Domain.Entities;
using IdentityAccessManagement.Domain.Enums;
using IdentityAccessManagement.Domain.ValueObjects;
using IdentityAccessManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace IdentityAccessManagement.Infrastructure.Persistence.Repositories;

public sealed class OtpChallengeRepository : IOtpChallengeRepository
{
    private readonly IdentityAccessDbContext _context;

    public OtpChallengeRepository(IdentityAccessDbContext context)
    {
        _context = context;
    }

    public Task<OtpChallenge?> GetLatestPendingAsync(
        PhoneNumber phoneNumber,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default)
    {
        return _context.OtpChallenges
            .Where(x =>
                x.PhoneNumber == phoneNumber &&
                x.Purpose == purpose &&
                x.Status == OtpStatus.Pending)
            .OrderByDescending(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> HasRecentChallengeAsync(
        PhoneNumber phoneNumber,
        OtpPurpose purpose,
        DateTime sinceUtc,
        CancellationToken cancellationToken = default)
    {
        return _context.OtpChallenges.AnyAsync(
            x =>
                x.PhoneNumber == phoneNumber &&
                x.Purpose == purpose &&
                x.CreatedAtUtc >= sinceUtc,
            cancellationToken);
    }

    public async Task AddAsync(
        OtpChallenge challenge,
        CancellationToken cancellationToken = default)
    {
        await _context.OtpChallenges.AddAsync(
            challenge,
            cancellationToken);
    }

    public Task UpdateAsync(
        OtpChallenge challenge,
        CancellationToken cancellationToken = default)
    {
        _context.Entry(challenge).State = EntityState.Modified;

        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
