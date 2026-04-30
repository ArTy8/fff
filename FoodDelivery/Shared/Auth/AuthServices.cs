using System.Security.Cryptography;
using System.Text;

namespace FoodDelivery.Shared.Auth;

public class PasswordHasher
{
    public string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    public bool VerifyPassword(string password, string hash)
    {
        var hashOfInput = HashPassword(password);
        return hashOfInput.Equals(hash);
    }
}

public class JwtTokenProvider
{
    private readonly string _secretKey = "your-super-secret-key-that-is-long-enough-for-sha256";
    private readonly string _issuer = "FoodDeliveryApp";
    private readonly string _audience = "FoodDeliveryUsers";

    public string GenerateToken(string userId, string email)
    {
        // Simplified JWT generation (for demo purposes)
        var tokenData = $"{userId}:{email}:{DateTime.UtcNow.AddHours(24).Ticks}";
        var tokenBytes = Encoding.UTF8.GetBytes(tokenData);
        return Convert.ToBase64String(tokenBytes);
    }

    public bool ValidateToken(string token)
    {
        try
        {
            var decodedBytes = Convert.FromBase64String(token);
            var decodedString = Encoding.UTF8.GetString(decodedBytes);
            var parts = decodedString.Split(':');

            if (parts.Length != 3) return false;

            var expiry = long.Parse(parts[2]);
            return expiry > DateTime.UtcNow.Ticks;
        }
        catch
        {
            return false;
        }
    }
}
