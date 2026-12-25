namespace StockManagement.Api.Common.Storage;

public record ImageUploadResult(string Url, string PublicId);

public interface IImageStorageService
{
    Task<ImageUploadResult> UploadImageAsync(IFormFile file, string? subFolder = null, CancellationToken cancellationToken = default);
    Task DeleteImageAsync(string? publicId, CancellationToken cancellationToken = default);
}
