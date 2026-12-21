namespace TradingPro.Infrastructure.Identity;

// Filled from configuration section "Jwt". The SigningKey comes from user-secrets.
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "TradingPro";          // who created the token
    public string Audience { get; set; } = "TradingPro.Client"; // who it's meant for
    public string SigningKey { get; set; } = string.Empty;      // the secret that signs it
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}