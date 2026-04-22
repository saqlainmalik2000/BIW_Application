using BIW_Application.Models;

namespace BIW_Application.Services;

public interface ITokenService
{
    TokenResponse GenerateTokens(string username);
}
