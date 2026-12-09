using ECommerce.API.Models;

namespace ECommerce.API.Services.Auth;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}