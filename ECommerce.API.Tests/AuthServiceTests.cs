
using ECommerce.API.DTOs.Auth;
using ECommerce.API.Repositories.User;
using ECommerce.API.Services.Auth;
using Microsoft.AspNetCore.Identity;
using Moq;
using UserModel = ECommerce.API.Models.User;

namespace ECommerce.API.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly Mock<IPasswordHasher<UserModel>> _passwordHasherMock;
    private readonly Mock<IJwtTokenService> _jwtTokenServiceMock;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher<UserModel>>();
        _jwtTokenServiceMock = new Mock<IJwtTokenService>();

        _service = new AuthService(
            _repositoryMock.Object,
            _passwordHasherMock.Object,
            _jwtTokenServiceMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_CreatesCustomer_WhenEmailIsUnique()
    {
        var dto = new RegisterRequestDto
        {
            Name = " Test Customer ",
            Email = " CUSTOMER@Test.COM ",
            Password = "Customer@123"
        };

        _repositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync((UserModel?)null);

        _passwordHasherMock
            .Setup(p => p.HashPassword(
                It.IsAny<UserModel>(), "Customer@123"))
            .Returns("hashed-password");

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<UserModel>()))
            .ReturnsAsync((UserModel user) =>
            {
                user.UserId = 1;
                return user;
            });

        _jwtTokenServiceMock
            .Setup(j => j.GenerateToken(It.IsAny<UserModel>()))
            .Returns("jwt-token");

        var result = await _service.RegisterAsync(dto);

        Assert.Equal(1, result.UserId);
        Assert.Equal("Test Customer", result.Name);
        Assert.Equal("customer@test.com", result.Email);
        Assert.Equal("Customer", result.Role);
        Assert.Equal("jwt-token", result.Token);

        _repositoryMock.Verify(
            r => r.CreateAsync(It.Is<UserModel>(
                u => u.PasswordHash == "hashed-password"
                     && u.Role == "Customer")),
            Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ThrowsException_WhenEmailAlreadyExists()
    {
        _repositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(new UserModel
            {
                Email = "customer@test.com"
            });

        var dto = new RegisterRequestDto
        {
            Name = "Test Customer",
            Email = "customer@test.com",
            Password = "Customer@123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.RegisterAsync(dto));

        _repositoryMock.Verify(
            r => r.CreateAsync(It.IsAny<UserModel>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ReturnsToken_WhenCredentialsAreValid()
    {
        var user = new UserModel
        {
            UserId = 1,
            Name = "Test Customer",
            Email = "customer@test.com",
            PasswordHash = "hashed-password",
            Role = "Customer",
            IsActive = true
        };

        _repositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(p => p.VerifyHashedPassword(
                user, "hashed-password", "Customer@123"))
            .Returns(PasswordVerificationResult.Success);

        _jwtTokenServiceMock
            .Setup(j => j.GenerateToken(user))
            .Returns("jwt-token");

        var dto = new LoginRequestDto
        {
            Email = " CUSTOMER@Test.COM ",
            Password = "Customer@123"
        };

        var result = await _service.LoginAsync(dto);

        Assert.Equal("jwt-token", result.Token);
        Assert.Equal("Customer", result.Role);
    }

    [Fact]
    public async Task LoginAsync_ThrowsException_WhenPasswordIsInvalid()
    {
        var user = new UserModel
        {
            Email = "customer@test.com",
            PasswordHash = "hashed-password",
            IsActive = true
        };

        _repositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(p => p.VerifyHashedPassword(
                user, "hashed-password", "WrongPassword"))
            .Returns(PasswordVerificationResult.Failed);

        var dto = new LoginRequestDto
        {
            Email = "customer@test.com",
            Password = "WrongPassword"
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _service.LoginAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_ThrowsException_WhenUserDoesNotExist()
    {
        _repositoryMock
            .Setup(r => r.GetByEmailAsync("unknown@test.com"))
            .ReturnsAsync((UserModel?)null);

        var dto = new LoginRequestDto
        {
            Email = "unknown@test.com",
            Password = "Customer@123"
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _service.LoginAsync(dto));

        _passwordHasherMock.Verify(
            p => p.VerifyHashedPassword(
                It.IsAny<UserModel>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_RehashesPassword_WhenHasherRequestsUpgrade()
    {
        var user = new UserModel
        {
            UserId = 2,
            Email = "customer@test.com",
            PasswordHash = "old-hash",
            Role = "Customer",
            IsActive = true
        };
        _repositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(user);
        _passwordHasherMock
            .Setup(p => p.VerifyHashedPassword(user, "old-hash", "Customer@123"))
            .Returns(PasswordVerificationResult.SuccessRehashNeeded);
        _passwordHasherMock
            .Setup(p => p.HashPassword(user, "Customer@123"))
            .Returns("upgraded-hash");
        _jwtTokenServiceMock
            .Setup(j => j.GenerateToken(user))
            .Returns("jwt-token");

        await _service.LoginAsync(new LoginRequestDto
        {
            Email = "customer@test.com",
            Password = "Customer@123"
        });

        Assert.Equal("upgraded-hash", user.PasswordHash);
        _repositoryMock.Verify(r => r.UpdateAsync(user), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_RejectsInactiveAccount()
    {
        _repositoryMock
            .Setup(r => r.GetByEmailAsync("customer@test.com"))
            .ReturnsAsync(new UserModel
            {
                Email = "customer@test.com",
                PasswordHash = "stored-hash",
                IsActive = false
            });

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.LoginAsync(
            new LoginRequestDto { Email = "customer@test.com", Password = "Customer@123" }));

        _passwordHasherMock.Verify(p => p.VerifyHashedPassword(
            It.IsAny<UserModel>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}
