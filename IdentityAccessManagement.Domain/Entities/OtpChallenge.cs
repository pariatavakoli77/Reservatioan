
using IdentityAccessManagement.Domain.Enums;
using IdentityAccessManagement.Domain.ValueObjects;

namespace IdentityAccessManagement.Domain.Entities;

public class OtpChallenge
{
    public Guid Id { get; private set; }

    public PhoneNumber PhoneNumber { get; private set; } = null!;

    public OtpPurpose Purpose { get; private set; }

    public string CodeHash { get; private set; } = null!;

    public OtpStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? VerifiedAtUtc { get; private set; }

    public int FailedAttempts { get; private set; }

    public int MaxAttempts { get; private set; }

    private OtpChallenge()
    {
        // For EF Core
    }

    public OtpChallenge(
        PhoneNumber phoneNumber,
        OtpPurpose purpose,
        string codeHash,
        DateTime createdAtUtc,
        TimeSpan validityDuration,
        int maxAttempts = 5)
    {
        if (phoneNumber is null)
            throw new ArgumentNullException(nameof(phoneNumber));

        if (string.IsNullOrWhiteSpace(codeHash))
            throw new ArgumentException("Code hash is required.");

        if (validityDuration <= TimeSpan.Zero)
            throw new ArgumentException("Validity duration must be positive.");

        if (maxAttempts <= 0)
            throw new ArgumentException("Max attempts must be positive.");

        Id = Guid.NewGuid();

        PhoneNumber = phoneNumber;
        Purpose = purpose;
        CodeHash = codeHash;

        CreatedAtUtc = DateTime.SpecifyKind(
            createdAtUtc,
            DateTimeKind.Utc);

        ExpiresAtUtc = CreatedAtUtc.Add(validityDuration);

        MaxAttempts = maxAttempts;
        FailedAttempts = 0;

        Status = OtpStatus.Pending;
    }

    public bool IsExpired(DateTime nowUtc)
    {
        return nowUtc >= ExpiresAtUtc;
    }

    public void MarkAsVerified(DateTime nowUtc)
    {
        if (Status != OtpStatus.Pending)
            throw new InvalidOperationException(
                "OTP challenge is not pending.");

        if (IsExpired(nowUtc))
        {
            Status = OtpStatus.Expired;

            throw new InvalidOperationException(
                "OTP challenge has expired.");
        }

        if (FailedAttempts >= MaxAttempts)
            throw new InvalidOperationException(
                "Maximum verification attempts exceeded.");

        Status = OtpStatus.Verified;

        VerifiedAtUtc = DateTime.SpecifyKind(
            nowUtc,
            DateTimeKind.Utc);
    }

    public void RegisterFailedAttempt(DateTime nowUtc)
    {
        if (Status != OtpStatus.Pending)
            throw new InvalidOperationException(
                "OTP challenge is not pending.");

        if (IsExpired(nowUtc))
        {
            Status = OtpStatus.Expired;
            return;
        }

        FailedAttempts++;

        if (FailedAttempts >= MaxAttempts)
            Status = OtpStatus.Failed;
    }
}
