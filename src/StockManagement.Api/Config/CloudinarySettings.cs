namespace StockManagement.Api.Config;

public class CloudinarySettings
{
    public const string SectionName = "Cloudinary";

    public string Url { get; set; } = string.Empty;
    public string CloudName { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string ApiSecret { get; set; } = string.Empty;
    public string Folder { get; set; } = "stock-management";

    public (string CloudName, string ApiKey, string ApiSecret) ResolveCredentials()
    {
        var envUrl = Environment.GetEnvironmentVariable("CLOUDINARY_URL");
        var candidateUrl = !string.IsNullOrWhiteSpace(envUrl) ? envUrl : Url;

        if (!string.IsNullOrWhiteSpace(candidateUrl))
        {
            var trimmed = candidateUrl.Trim();
            if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) &&
                string.Equals(uri.Scheme, "cloudinary", StringComparison.OrdinalIgnoreCase))
            {
                var userInfo = uri.UserInfo.Split(':', 2);
                var key = StripAngleBrackets(Uri.UnescapeDataString(userInfo[0]));
                var secret = userInfo.Length > 1 ? StripAngleBrackets(Uri.UnescapeDataString(userInfo[1])) : string.Empty;
                var cloud = StripAngleBrackets(uri.Host);

                if (!string.IsNullOrWhiteSpace(cloud) &&
                    !string.IsNullOrWhiteSpace(key) &&
                    !string.IsNullOrWhiteSpace(secret))
                {
                    return (cloud, key, secret);
                }
            }
        }

        return (
            StripAngleBrackets(CloudName),
            StripAngleBrackets(ApiKey),
            StripAngleBrackets(ApiSecret));
    }

    private static string StripAngleBrackets(string value)
        => value.Trim().TrimStart('<').TrimEnd('>');
}
