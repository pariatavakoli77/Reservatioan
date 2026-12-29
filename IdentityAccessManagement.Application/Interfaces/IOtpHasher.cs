
using IdentityAccessManagement.Domain.Enums;
using IdentityAccessManagement.Domain.ValueObjects;

namespace IdentityAccessManagement.Application.Interfaces;

public interface IOtpHasher
{
    string Hash(
        string code,
        PhoneNumber phoneNumber,
        OtpPurpose purpose);

    bool Verify(
        string code,
        string codeHash,
        PhoneNumber phoneNumber,
        OtpPurpose purpose);
}
