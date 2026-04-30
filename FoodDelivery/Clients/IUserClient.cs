using FoodDelivery.Models.User;
using FoodDelivery.Shared.Auth;
using FoodDelivery.Shared.Exceptions;

namespace FoodDelivery.Clients;

public interface IUserClient
{
    Task<User> GetUserByIdAsync(string id);
    Task<User?> GetUserByEmailAsync(string email);
    Task<User> CreateUserAsync(User user);
    Task<bool> UserExistsByEmailAsync(string email);
}

public class UserClient : IUserClient
{
    private readonly List<User> _users = new();
    private readonly PasswordHasher _passwordHasher;

    public UserClient()
    {
        _passwordHasher = new PasswordHasher();
        InitializeSampleData();
    }

    public Task<User> GetUserByIdAsync(string id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user is null)
            throw new NotFoundException($"User with id {id} not found");
        return Task.FromResult(user);
    }

    public Task<User?> GetUserByEmailAsync(string email)
    {
        var user = _users.FirstOrDefault(u => u.Email == email);
        return Task.FromResult(user);
    }

    public Task<User> CreateUserAsync(User user)
    {
        if (string.IsNullOrEmpty(user.Email))
            throw new ValidationException("Email is required");

        if (_users.Any(u => u.Email == user.Email))
            throw new ConflictException($"User with email {user.Email} already exists");

        _users.Add(user);
        return Task.FromResult(user);
    }

    public Task<bool> UserExistsByEmailAsync(string email)
    {
        return Task.FromResult(_users.Any(u => u.Email == email));
    }

    private void InitializeSampleData()
    {
        var hasher = new PasswordHasher();
        var user1 = new User
        {
            Id = "user-1",
            Email = "john@example.com",
            PasswordHash = hasher.HashPassword("password123"),
            Name = "John Doe",
            Phone = "+1234567890"
        };

        _users.Add(user1);
    }
}
