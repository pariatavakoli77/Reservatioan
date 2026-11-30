
using MyApplication.Models;
using MyDomain.Entities;
using ReservatioanWebApplication.MyDomain.Entities;

namespace ReservatioanWebApplication.MyApplication.Interfaces;

public interface ITokenService
{
    AccessTokenInfo CreateAccessToken(User user);
}
