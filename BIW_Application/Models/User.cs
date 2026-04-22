namespace BIW_Application.Models;

public class User
{
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!; // simple hash
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
}
