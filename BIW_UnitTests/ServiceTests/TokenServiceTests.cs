using BIW_Application.Models;
using BIW_Application.Services;
using Microsoft.Extensions.Options;

namespace BIW_Application.Tests
{
    [TestClass]
    public class TokenServiceTests
    {
        [TestMethod]
        public void GenerateTokens_Produces_Access_And_Refresh_And_Saves_Refresh()
        {
            var jwt = new JwtSettings
            {
                Secret = "UnitTestSecretWhichShouldBeLongEnough12345!",
                Issuer = "Test",
                Audience = "TestAudience",
                AccessTokenExpirationMinutes = 60,
                RefreshTokenExpirationDays = 7
            };

            var options = Options.Create(jwt);
            var userService = new UserService();
            var username = "dave";
            userService.Register(username, "pw");

            var tokenService = new TokenService(options, userService);
            var tokens = tokenService.GenerateTokens(username);

            Assert.IsFalse(string.IsNullOrEmpty(tokens.AccessToken));
            Assert.IsFalse(string.IsNullOrEmpty(tokens.RefreshToken));
            Assert.IsTrue(tokens.AccessTokenExpiry > DateTime.UtcNow);
            Assert.IsTrue(tokens.RefreshTokenExpiry > DateTime.UtcNow);

            var user = userService.GetByUsername(username);
            Assert.IsNotNull(user);
            Assert.AreEqual(tokens.RefreshToken, user!.RefreshToken);
        }
    }
}
