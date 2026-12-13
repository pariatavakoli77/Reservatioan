
using IdentityAccessManagement.Application.Interfaces;
using IdentityAccessManagement.Application.Models;
using IdentityAccessManagement.Domain.Entities;
using IdentityAccessManagement.Domain.Enums;
using IdentityAccessManagement.Domain.ValueObjects;

namespace IdentityAccessManagement.Application.Features.Authentication.RequestOtp;

public sealed class RequestOtpCommandHandler
{
    private static readonly TimeSpan OtpValidityDuration =
        TimeSpan.FromMinutes(5);

    private static readonly TimeSpan ResendCooldown =
        TimeSpan.FromSeconds(60);

    private const int MaxAttempts = 5;

    private readonly IOtpChallengeRepository _repository;
    private readonly IOtpCodeGenerator _codeGenerator;
    private readonly IOtpHasher _hasher;
    private readonly IOtpDeliveryService _deliveryService;
    private readonly IUserAccountService _userAccountService;
    private readonly TimeProvider _timeProvider;

    public RequestOtpCommandHandler(
        IOtpChallengeRepository repository,
        IOtpCodeGenerator codeGenerator,
        IOtpHasher hasher,
        IOtpDeliveryService deliveryService,
        IUserAccountService userAccountService,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _codeGenerator = codeGenerator;
        _hasher = hasher;
        _deliveryService = deliveryService;
        _userAccountService = userAccountService;
        _timeProvider = timeProvider;
    }

    public async Task<ApplicationResult<OtpRequestInfo>> Handle(
        RequestOtpCommand command,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(command.Purpose))
        {
            return ApplicationResult<OtpRequestInfo>.Failure(
                "OTP purpose is invalid.");
        }

        PhoneNumber phoneNumber;

        try
        {
            phoneNumber = new PhoneNumber(command.PhoneNumber);
        }
        catch (ArgumentException)
        {
            return ApplicationResult<OtpRequestInfo>.Failure(
                "Phone number is invalid.");
        }

        var user = await _userAccountService.GetByPhoneNumberAsync(
            phoneNumber.Value,
            cancellationToken);

        if (command.Purpose == OtpPurpose.Login)
        {
            if (user is null)
            {
                return ApplicationResult<OtpRequestInfo>.Failure(
                    "No account exists for this phone number.");
            }

            if (!user.IsActive)
            {
                return ApplicationResult<OtpRequestInfo>.Failure(
                    "User account is not active.");
            }

            if (!user.IsPhoneNumberVerified)
            {
                return ApplicationResult<OtpRequestInfo>.Failure(
                    "Phone number has not been verified.");
            }
        }

        if (command.Purpose == OtpPurpose.VerifyPhoneNumber &&
            user is not null &&
            user.IsPhoneNumberVerified)
        {
            return ApplicationResult<OtpRequestInfo>.Failure(
                "Phone number is already verified.");
        }

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;

        var hasRecentChallenge =
            await _repository.HasRecentChallengeAsync(
                phoneNumber,
                command.Purpose,
                nowUtc.Subtract(ResendCooldown),
                cancellationToken);

        if (hasRecentChallenge)
        {
            return ApplicationResult<OtpRequestInfo>.Failure(
                "Please wait before requesting another OTP.");
        }

        var code = _codeGenerator.GenerateCode();

        var codeHash = _hasher.Hash(
            code,
            phoneNumber,
            command.Purpose);

        var challenge = new OtpChallenge(
            phoneNumber,
            command.Purpose,
            codeHash,
            nowUtc,
            OtpValidityDuration,
            MaxAttempts);

        await _repository.AddAsync(
            challenge,
            cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        await _deliveryService.SendAsync(
            phoneNumber,
            code,
            cancellationToken);

        var result = new OtpRequestInfo(
            challenge.ExpiresAtUtc,
            (int)ResendCooldown.TotalSeconds);

        return ApplicationResult<OtpRequestInfo>.Success(result);
    }
}
