using ECommerce.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.API.Services.Auth;

public class JwtTokenService : IJwtTokenService
{
	private readonly IConfiguration _configuration;

	public JwtTokenService(IConfiguration configuration)
	{
		_configuration = configuration;
	}

	public string GenerateToken(User user)
	{
		var jwtSettings = _configuration.GetSection("Jwt");
		var issuer = jwtSettings["Issuer"];
		var audience = jwtSettings["Audience"];
		var secret = jwtSettings["Key"];

		if (string.IsNullOrWhiteSpace(issuer) ||
			string.IsNullOrWhiteSpace(audience) ||
			string.IsNullOrWhiteSpace(secret) ||
			Encoding.UTF8.GetByteCount(secret) < 32)
		{
			throw new InvalidOperationException(
				"JWT issuer, audience, and a signing key of at least 32 UTF-8 bytes must be configured.");
		}

		if (user.Role is not UserRoles.Admin and not UserRoles.Customer)
		{
			throw new InvalidOperationException("The user has an unsupported role.");
		}

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
		var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
		var claims = new[]
		{
			new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
			new Claim(ClaimTypes.Name, user.Name),
			new Claim(ClaimTypes.Email, user.Email),
			new Claim(ClaimTypes.Role, user.Role)
		};

		var token = new JwtSecurityToken(
			issuer: issuer,
			audience: audience,
			claims: claims,
			expires: DateTime.UtcNow.AddMinutes(30),
			signingCredentials: credentials);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}
}