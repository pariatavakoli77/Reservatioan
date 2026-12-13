
namespace IdentityAccessManagement.Application.Models;

public sealed record AccessTokenInfo(
    string Token,
    DateTime ExpiresAtUtc
);
