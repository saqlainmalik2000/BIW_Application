using BIW_Application.Models;

namespace BIW_Application.Services;

public interface IUserService
{
    bool Register(string username, string password);
    User? ValidateCredentials(string username, string password);
    User? GetByUsername(string username);
    User? GetByRefreshToken(string refreshToken);
    void SaveRefreshToken(string username, string refreshToken, DateTime expiry);
    bool ValidateRefreshToken(string username, string refreshToken);
    void RemoveRefreshToken(string username);
}
