namespace CodeWithMixx.API.Infrastructure.Files;

public interface IFileService
{
    Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct);
    Task RemoveAsync(string key, CancellationToken ct);
    Task<string> GetDownloadUrlAsync(string key, string fileName, TimeSpan expiresIn);
}
