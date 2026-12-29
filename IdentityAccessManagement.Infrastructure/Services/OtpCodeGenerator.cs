
using System.Security.Cryptography;
using IdentityAccessManagement.Application.Interfaces;

namespace IdentityAccessManagement.Infrastructure.Services;

public sealed class OtpCodeGenerator : IOtpCodeGenerator
{
    public string GenerateCode()
    {
        var code = RandomNumberGenerator.GetInt32(0, 1_000_000);

        return code.ToString("D6");
    }
}
