namespace BIW_Application.Models;

public class TokenResponse
{
    public string AccessToken { get; set; } = null!;
    public DateTime AccessTokenExpiry { get; set; }
    public string RefreshToken { get; set; } = null!;
    public DateTime RefreshTokenExpiry { get; set; }
}
