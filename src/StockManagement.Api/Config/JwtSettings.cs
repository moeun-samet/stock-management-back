namespace StockManagement.Api.Config;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "StockManagement.Api";
    public string Audience { get; set; } = "StockManagement.Clients";
    public string SecretKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 7;

    public string ResolveSecretKey()
    {
        var envSecret = Environment.GetEnvironmentVariable("JWT_SECRET_KEY");
        return !string.IsNullOrWhiteSpace(envSecret) ? envSecret : SecretKey;
    }
}
