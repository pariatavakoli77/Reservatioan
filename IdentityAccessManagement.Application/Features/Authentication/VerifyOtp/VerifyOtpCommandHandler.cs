
using IdentityAccessManagement.Application.Interfaces;
using IdentityAccessManagement.Application.Models;
using IdentityAccessManagement.Domain.Enums;
using IdentityAccessManagement.Domain.ValueObjects;

namespace IdentityAccessManagement.Application.Features.Authentication.VerifyOtp;

public sealed class VerifyOtpCommandHandler
{
    private readonly IOtpChallengeRepository _repository;
    private readonly IOtpHasher _hasher;
    private readonly IUserAccountService _userAccountService;
    private readonly IAccessTokenService _accessTokenService;
    private readonly TimeProvider _timeProvider;

    public VerifyOtpCommandHandler(
        IOtpChallengeRepository repository,
        IOtpHasher hasher,
        IUserAccountService userAccountService,
        IAccessTokenService accessTokenService,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _hasher = hasher;
        _userAccountService = userAccountService;
        _accessTokenService = accessTokenService;
        _timeProvider = timeProvider;
    }

    public async Task<ApplicationResult<VerifyOtpResult>> Handle(
        VerifyOtpCommand command,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(command.Purpose))
        {
            return ApplicationResult<VerifyOtpResult>.Failure(
                "OTP purpose is invalid.");
        }

        if (string.IsNullOrWhiteSpace(command.Code))
        {
            return ApplicationResult<VerifyOtpResult>.Failure(
                "OTP code is required.");
        }

        PhoneNumber phoneNumber;

        try
        {
            phoneNumber = new PhoneNumber(command.PhoneNumber);
        }
        catch (ArgumentException)
        {
            return ApplicationResult<VerifyOtpResult>.Failure(
                "Phone number is invalid.");
        }

        var challenge = await _repository.GetLatestPendingAsync(
            phoneNumber,
            command.Purpose,
            cancellationToken);

        if (challenge is null)
        {
            return ApplicationResult<VerifyOtpResult>.Failure(
                "No active OTP challenge was found.");
        }

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;

        if (challenge.IsExpired(nowUtc))
        {
            try
            {
                challenge.MarkAsVerified(nowUtc);
            }
            catch (InvalidOperationException)
            {
                await _repository.UpdateAsync(
                    challenge,
                    cancellationToken);

                await _repository.SaveChangesAsync(cancellationToken);
            }

            return ApplicationResult<VerifyOtpResult>.Failure(
                "OTP code has expired.");
        }

        var isValid = _hasher.Verify(
            command.Code,
            challenge.CodeHash,
            phoneNumber,
            command.Purpose);

        if (!isValid)
        {
            challenge.RegisterFailedAttempt(nowUtc);

            await _repository.UpdateAsync(
                challenge,
                cancellationToken);

            await _repository.SaveChangesAsync(cancellationToken);

            return ApplicationResult<VerifyOtpResult>.Failure(
                "OTP code is incorrect.");
        }

        try
        {
            challenge.MarkAsVerified(nowUtc);
        }
        catch (InvalidOperationException exception)
        {
            await _repository.UpdateAsync(
                challenge,
                cancellationToken);

            await _repository.SaveChangesAsync(cancellationToken);

            return ApplicationResult<VerifyOtpResult>.Failure(
                exception.Message);
        }

        await _repository.UpdateAsync(
            challenge,
            cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        if (command.Purpose == OtpPurpose.VerifyPhoneNumber)
        {
            return ApplicationResult<VerifyOtpResult>.Success(
                new VerifyOtpResult(
                    true,
                    null,
                    null));
        }

        var user = await _userAccountService.GetByPhoneNumberAsync(
            phoneNumber.Value,
            cancellationToken);

        if (user is null || !user.IsActive)
        {
            return ApplicationResult<VerifyOtpResult>.Failure(
                "User account is not available.");
        }

        if (!user.IsPhoneNumberVerified)
        {
            return ApplicationResult<VerifyOtpResult>.Failure(
                "Phone number has not been verified.");
        }

        var accessToken = _accessTokenService.CreateAccessToken(user);

        return ApplicationResult<VerifyOtpResult>.Success(
            new VerifyOtpResult(
                true,
                user,
                accessToken));
    }
}
