
using IdentityAccessManagement.Application.Models;

namespace IdentityAccessManagement.Application.Interfaces;

public interface IAccessTokenService
{
    AccessTokenInfo CreateAccessToken(UserAccountInfo user);
}
