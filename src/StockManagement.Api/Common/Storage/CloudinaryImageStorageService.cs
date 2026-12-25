using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using StockManagement.Api.Common.Exceptions;
using StockManagement.Api.Config;

namespace StockManagement.Api.Common.Storage;

public class CloudinaryImageStorageService : IImageStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private readonly CloudinarySettings _settings;
    private readonly ILogger<CloudinaryImageStorageService> _logger;
    private readonly Cloudinary? _cloudinary;

    public CloudinaryImageStorageService(
        IOptions<CloudinarySettings> options,
        ILogger<CloudinaryImageStorageService> logger)
    {
        _settings = options.Value;
        _logger = logger;

        var (cloudName, apiKey, apiSecret) = _settings.ResolveCredentials();
        if (!string.IsNullOrWhiteSpace(cloudName) &&
            !string.IsNullOrWhiteSpace(apiKey) &&
            !string.IsNullOrWhiteSpace(apiSecret))
        {
            var account = new Account(cloudName, apiKey, apiSecret);
            _cloudinary = new Cloudinary(account) { Api = { Secure = true } };
        }
        else
        {
            _logger.LogWarning("Cloudinary credentials are not configured. Image uploads will fail until configured.");
        }
    }

    public async Task<ImageUploadResult> UploadImageAsync(
        IFormFile file,
        string? subFolder = null,
        CancellationToken cancellationToken = default)
    {
        if (_cloudinary is null)
        {
            throw new BadRequestException("Cloudinary is not configured on the server.");
        }

        if (file is null || file.Length == 0)
        {
            throw new BadRequestException("Image file is empty.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new BadRequestException("Image file exceeds the maximum allowed size of 5 MB.");
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            throw new BadRequestException("Only .jpg, .jpeg, .png, .webp, and .gif images are allowed.");
        }

        var folder = string.IsNullOrWhiteSpace(subFolder)
            ? _settings.Folder
            : $"{_settings.Folder.TrimEnd('/')}/{subFolder.Trim('/')}";

        await using var stream = file.OpenReadStream();
        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = folder,
            UseFilename = false,
            UniqueFilename = true,
            Overwrite = false,
            Transformation = new Transformation().Quality("auto").FetchFormat("auto")
        };

        var result = await _cloudinary.UploadAsync(uploadParams, cancellationToken);
        if (result.Error is not null || string.IsNullOrWhiteSpace(result.SecureUrl?.ToString()))
        {
            _logger.LogError("Cloudinary upload failed: {Error}", result.Error?.Message);
            throw new AppException($"Failed to upload image: {result.Error?.Message ?? "Unknown error"}",
                StatusCodes.Status502BadGateway);
        }

        return new ImageUploadResult(result.SecureUrl.ToString(), result.PublicId);
    }

    public async Task DeleteImageAsync(string? publicId, CancellationToken cancellationToken = default)
    {
        if (_cloudinary is null || string.IsNullOrWhiteSpace(publicId))
        {
            return;
        }

        var deleteParams = new DeletionParams(publicId);
        var result = await _cloudinary.DestroyAsync(deleteParams);
        if (result.Error is not null)
        {
            _logger.LogWarning("Cloudinary delete failed for {PublicId}: {Error}", publicId, result.Error.Message);
        }
    }
}
