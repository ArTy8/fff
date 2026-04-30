using FoodDelivery.Clients;
using FoodDelivery.Controllers;
using FoodDelivery.Models.User;
using FoodDelivery.Shared.Auth;
using FoodDelivery.Shared.Exceptions;
using Moq;

namespace FoodDelivery.Tests.Controllers;

public class UserHandlerTests
{
    private readonly Mock<IUserClient> _userClientMock;
    private readonly PasswordHasher _passwordHasher;
    private readonly JwtTokenProvider _tokenProvider;
    private readonly UserHandler _handler;

    public UserHandlerTests()
    {
        _userClientMock = new Mock<IUserClient>();
        _passwordHasher = new PasswordHasher();
        _tokenProvider = new JwtTokenProvider();
        _handler = new UserHandler(_userClientMock.Object, _passwordHasher, _tokenProvider);
    }

    [Fact]
    public async Task RegisterAsync_WithValidRequest_ShouldRegisterUser()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "newuser@example.com",
            Password = "password123",
            Name = "New User",
            Phone = "+9876543210"
        };

        var createdUser = new User
        {
            Id = "user-new",
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Name = request.Name,
            Phone = request.Phone
        };

        _userClientMock
            .Setup(x => x.GetUserByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        _userClientMock
            .Setup(x => x.CreateUserAsync(It.IsAny<User>()))
            .ReturnsAsync(createdUser);

        // Act
        var result = await _handler.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.NotNull(result.User);
        Assert.Equal(request.Email, result.User.Email);
    }

    [Fact]
    public async Task RegisterAsync_WithDuplicateEmail_ShouldThrowConflictException()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "existing@example.com",
            Password = "password123",
            Name = "New User",
            Phone = "+9876543210"
        };

        var existingUser = new User
        {
            Email = request.Email,
            PasswordHash = "hash"
        };

        _userClientMock
            .Setup(x => x.GetUserByEmailAsync(request.Email))
            .ReturnsAsync(existingUser);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.RegisterAsync(request)
        );
    }

    [Fact]
    public async Task RegisterAsync_WithMissingEmail_ShouldThrowValidationException()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = string.Empty,
            Password = "password123",
            Name = "New User",
            Phone = "+9876543210"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.RegisterAsync(request)
        );
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "user@example.com",
            Password = "password123"
        };

        var hashedPassword = _passwordHasher.HashPassword(request.Password);
        var user = new User
        {
            Id = "user-1",
            Email = request.Email,
            PasswordHash = hashedPassword,
            Name = "Test User",
            Phone = "+1234567890"
        };

        _userClientMock
            .Setup(x => x.GetUserByEmailAsync(request.Email))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.NotNull(result.User);
        Assert.Equal(request.Email, result.User.Email);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "user@example.com",
            Password = "wrongpassword"
        };

        var hashedPassword = _passwordHasher.HashPassword("correctpassword");
        var user = new User
        {
            Id = "user-1",
            Email = request.Email,
            PasswordHash = hashedPassword
        };

        _userClientMock
            .Setup(x => x.GetUserByEmailAsync(request.Email))
            .ReturnsAsync(user);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _handler.LoginAsync(request)
        );
    }

    [Fact]
    public async Task LoginAsync_WithNonExistentUser_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "password123"
        };

        _userClientMock
            .Setup(x => x.GetUserByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _handler.LoginAsync(request)
        );
    }
}
