using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using BIW_Application.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace BIW_Application.Services;

public class TokenService : ITokenService
{
    private readonly JwtSettings _settings;
    private readonly IUserService _userService;

    public TokenService(IOptions<JwtSettings> options, IUserService userService)
    {
        _settings = options.Value;
        _userService = userService;
    }

    public TokenResponse GenerateTokens(string username)
    {
        var now = DateTime.UtcNow;
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_settings.AccessTokenExpirationMinutes),
            signingCredentials: creds
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        // refresh token
        var refreshToken = GenerateRefreshToken();
        var refreshExpiry = now.AddDays(_settings.RefreshTokenExpirationDays);

        // save refresh token to user
        _userService.SaveRefreshToken(username, refreshToken, refreshExpiry);

        return new TokenResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiry = token.ValidTo,
            RefreshToken = refreshToken,
            RefreshTokenExpiry = refreshExpiry
        };
    }

    private static string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}
