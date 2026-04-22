namespace BIW_Application.Models
{
    public class JwtSettings
    {
        public string Secret { get; set; } = "ThisIsAReplacementSecretChangeMe!123";
        public string Issuer { get; set; } = "MyApp";
        public string Audience { get; set; } = "MyAppUsers";
        public int AccessTokenExpirationMinutes { get; set; } = 15;
        public int RefreshTokenExpirationDays { get; set; } = 7;
    }
}
