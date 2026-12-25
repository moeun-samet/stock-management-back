namespace StockManagement.Api.Config;

public class CorsSettings
{
    public const string SectionName = "Cors";
    public const string PolicyName = "DefaultCorsPolicy";

    public string[] AllowedOrigins { get; set; } = [];
}
