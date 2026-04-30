using FoodDelivery.Models.User;
using FoodDelivery.Shared.Auth;
using FoodDelivery.Shared.Exceptions;

namespace FoodDelivery.Controllers;

public class UserHandler
{
    private readonly IUserClient _userClient;
    private readonly PasswordHasher _passwordHasher;
    private readonly JwtTokenProvider _tokenProvider;

    public UserHandler(IUserClient userClient, PasswordHasher passwordHasher, JwtTokenProvider tokenProvider)
    {
        _userClient = userClient;
        _passwordHasher = passwordHasher;
        _tokenProvider = tokenProvider;
    }

    public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrEmpty(request.Email))
            throw new ValidationException("Email is required");
        if (string.IsNullOrEmpty(request.Password))
            throw new ValidationException("Password is required");
        if (string.IsNullOrEmpty(request.Name))
            throw new ValidationException("Name is required");
        if (string.IsNullOrEmpty(request.Phone))
            throw new ValidationException("Phone is required");

        // Validate email format
        if (!request.Email.Contains("@"))
            throw new ValidationException("Invalid email format");

        // Check if user already exists
        var existingUser = await _userClient.GetUserByEmailAsync(request.Email);
        if (existingUser is not null)
            throw new ConflictException($"User with email '{request.Email}' already exists");

        // Create new user
        var user = new User
        {
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Name = request.Name,
            Phone = request.Phone
        };

        var createdUser = await _userClient.CreateUserAsync(user);
        var token = _tokenProvider.GenerateToken(createdUser.Id, createdUser.Email);

        return new LoginResponse
        {
            Token = token,
            User = new UserDto
            {
                Id = createdUser.Id,
                Email = createdUser.Email,
                Name = createdUser.Name,
                Phone = createdUser.Phone
            }
        };
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Email))
            throw new ValidationException("Email is required");
        if (string.IsNullOrEmpty(request.Password))
            throw new ValidationException("Password is required");

        var user = await _userClient.GetUserByEmailAsync(request.Email);
        if (user is null)
            throw new UnauthorizedException("Invalid email or password");

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password");

        var token = _tokenProvider.GenerateToken(user.Id, user.Email);

        return new LoginResponse
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                Phone = user.Phone
            }
        };
    }

    public async Task<UserDto> GetUserAsync(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            throw new ValidationException("User ID cannot be empty");

        var user = await _userClient.GetUserByIdAsync(userId);
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Phone = user.Phone
        };
    }
}
