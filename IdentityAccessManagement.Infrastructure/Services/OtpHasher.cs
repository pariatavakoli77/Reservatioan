
using System.Security.Cryptography;
using System.Text;
using IdentityAccessManagement.Application.Interfaces;
using IdentityAccessManagement.Domain.Enums;
using IdentityAccessManagement.Domain.ValueObjects;
using IdentityAccessManagement.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace IdentityAccessManagement.Infrastructure.Services;

public sealed class OtpHasher : IOtpHasher
{
    private readonly byte[] _secretKey;

    public OtpHasher(IOptions<OtpHashingOptions> options)
    {
        var key = options.Value.SecretKey;

        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException(
                "OTP hashing secret key is not configured.");

        _secretKey = Encoding.UTF8.GetBytes(key);

        if (_secretKey.Length < 32)
            throw new InvalidOperationException(
                "OTP hashing secret key must contain at least 32 bytes.");
    }

    public string Hash(
        string code,
        PhoneNumber phoneNumber,
        OtpPurpose purpose)
    {
        var input = $"{phoneNumber.Value}|{purpose}|{code}";

        var hash = HMACSHA256.HashData(
            _secretKey,
            Encoding.UTF8.GetBytes(input));

        return Convert.ToHexString(hash);
    }

    public bool Verify(
        string code,
        string codeHash,
        PhoneNumber phoneNumber,
        OtpPurpose purpose)
    {
        if (string.IsNullOrWhiteSpace(codeHash))
            return false;

        try
        {
            var expectedHash = Convert.FromHexString(
                Hash(code, phoneNumber, purpose));

            var actualHash = Convert.FromHexString(codeHash);

            return CryptographicOperations.FixedTimeEquals(
                expectedHash,
                actualHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
