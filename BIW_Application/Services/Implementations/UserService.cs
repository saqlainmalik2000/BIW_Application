using System.Security.Cryptography;
using System.Text;
using BIW_Application.Models;

namespace BIW_Application.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = new();

    public bool Register(string username, string password)
    {
        if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            return false;

        var user = new User
        {
            Username = username,
            PasswordHash = Hash(password)
        };
        _users.Add(user);
        return true;
    }

    public User? ValidateCredentials(string username, string password)
    {
        var hash = Hash(password);
        return _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.PasswordHash == hash);
    }

    public User? GetByUsername(string username)
    {
        return _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
    }

    public void SaveRefreshToken(string username, string refreshToken, DateTime expiry)
    {
        var user = GetByUsername(username);
        if (user == null) return;
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = expiry;
    }

    public User? GetByRefreshToken(string refreshToken)
    {
        return _users.FirstOrDefault(u => u.RefreshToken == refreshToken);
    }

    public bool ValidateRefreshToken(string username, string refreshToken)
    {
        var user = GetByUsername(username);
        if (user == null) return false;
        if (user.RefreshToken != refreshToken) return false;
        if (!user.RefreshTokenExpiry.HasValue) return false;
        return user.RefreshTokenExpiry.Value > DateTime.UtcNow;
    }

    public void RemoveRefreshToken(string username)
    {
        var user = GetByUsername(username);
        if (user == null) return;
        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
    }

    private static string Hash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
}
