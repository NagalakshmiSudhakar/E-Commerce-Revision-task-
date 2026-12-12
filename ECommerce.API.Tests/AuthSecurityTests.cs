using ECommerce.API.Controllers;
using ECommerce.API.Models;
using ECommerce.API.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.API.Tests;

public class AuthSecurityTests
{
    private const string SigningSecret = "test-only-signing-key-that-is-at-least-32-bytes";

    [Fact]
    public void PasswordHasher_StoresVerifiableHashInsteadOfPlaintext()
    {
        var user = new User { Email = "customer@example.com" };
        var hasher = new PasswordHasher<User>();
        const string password = "Customer@123";

        var hash = hasher.HashPassword(user, password);

        Assert.NotEqual(password, hash);
        Assert.Equal(PasswordVerificationResult.Success,
            hasher.VerifyHashedPassword(user, hash, password));
        Assert.Equal(PasswordVerificationResult.Failed,
            hasher.VerifyHashedPassword(user, hash, "wrong-password"));
    }

    [Fact]
    public void JwtTokenService_GeneratesTokenWithRoleAndValidSignature()
    {
        var token = CreateJwtTokenService().GenerateToken(new User
        {
            UserId = 12,
            Name = "Site Admin",
            Email = "admin@example.com",
            Role = UserRoles.Admin
        });

        var principal = ValidateToken(token, SigningSecret);

        Assert.Equal("12", principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.Equal(UserRoles.Admin, principal.FindFirstValue(ClaimTypes.Role));
    }

    [Fact]
    public void JwtValidation_RejectsTokenSignedByDifferentKey()
    {
        var token = CreateJwtTokenService().GenerateToken(new User
        {
            UserId = 1,
            Name = "Customer",
            Email = "customer@example.com",
            Role = UserRoles.Customer
        });

        Assert.ThrowsAny<SecurityTokenException>(() => ValidateToken(token,
            "different-test-signing-key-that-is-32-bytes-long"));
    }

    [Fact]
    public void JwtValidation_RejectsExpiredToken()
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningSecret));
        var token = new JwtSecurityToken(
            issuer: "ECommerce.API",
            audience: "ECommerce.Client",
            claims: [new Claim(ClaimTypes.Role, UserRoles.Customer)],
            expires: DateTime.UtcNow.AddMinutes(-1),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        Assert.Throws<SecurityTokenExpiredException>(() => ValidateToken(
            new JwtSecurityTokenHandler().WriteToken(token), SigningSecret));
    }

    [Fact]
    public async Task AdminRoleRequirement_AllowsAdminsAndRejectsCustomers()
    {
        var requirement = new RolesAuthorizationRequirement([UserRoles.Admin]);
        var admin = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, UserRoles.Admin)], "test"));
        var customer = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, UserRoles.Customer)], "test"));

        var adminContext = new AuthorizationHandlerContext([requirement], admin, null);
        await requirement.HandleAsync(adminContext);
        Assert.True(adminContext.HasSucceeded);

        var customerContext = new AuthorizationHandlerContext([requirement], customer, null);
        await requirement.HandleAsync(customerContext);
        Assert.False(customerContext.HasSucceeded);
    }

    [Fact]
    public void ProductAndCategoryWriteActions_RequireAdminRole()
    {
        AssertAdminAuthorization(typeof(ProductController), nameof(ProductController.Create));
        AssertAdminAuthorization(typeof(ProductController), nameof(ProductController.Update));
        AssertAdminAuthorization(typeof(ProductController), nameof(ProductController.Delete));
        AssertAdminAuthorization(typeof(CategoryController), nameof(CategoryController.Create));
        AssertAdminAuthorization(typeof(CategoryController), nameof(CategoryController.Update));
        AssertAdminAuthorization(typeof(CategoryController), nameof(CategoryController.Delete));
    }

    private static JwtTokenService CreateJwtTokenService()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Issuer"] = "ECommerce.API",
            ["Jwt:Audience"] = "ECommerce.Client",
            ["Jwt:Key"] = SigningSecret
        };
        return new JwtTokenService(new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build());
    }

    private static ClaimsPrincipal ValidateToken(string token, string secret)
    {
        var handler = new JwtSecurityTokenHandler();
        return handler.ValidateToken(token, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "ECommerce.API",
            ValidateAudience = true,
            ValidAudience = "ECommerce.Client",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
            ValidateLifetime = true,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero
        }, out _);
    }

    private static void AssertAdminAuthorization(Type controllerType, string methodName)
    {
        var method = controllerType.GetMethod(methodName);
        Assert.NotNull(method);
        var authorization = method!.GetCustomAttributes(typeof(AuthorizeAttribute), false)
            .Cast<AuthorizeAttribute>()
            .Single();
        Assert.Equal(UserRoles.Admin, authorization.Roles);
    }
}
