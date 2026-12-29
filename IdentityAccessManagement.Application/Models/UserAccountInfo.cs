
namespace IdentityAccessManagement.Application.Models;

public sealed record UserAccountInfo(
    Guid Id,
    string PhoneNumber,
    string FirstName,
    string LastName,
    IReadOnlyCollection<string> Roles,
    bool IsPhoneNumberVerified,
    bool IsActive
);
