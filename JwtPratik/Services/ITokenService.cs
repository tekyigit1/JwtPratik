using JwtPratik.Models;

namespace JwtPratik.Services;

public interface ITokenService
{
    (string token, DateTime expiresAt) CreateToken(User user);
}
