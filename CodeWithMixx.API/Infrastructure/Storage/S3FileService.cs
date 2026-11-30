using Amazon.S3;
using Amazon.S3.Model;
using CodeWithMixx.API.Common.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace CodeWithMixx.API.Infrastructure.Storage;

public class S3FileService(IAmazonS3 s3, IOptions<StorageOptions> options, TimeProvider timeProvider) : IFileService
{
    private readonly StorageOptions _options = options.Value;

    public async Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct)
    {
        var request = new PutObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false
        };

        await s3.PutObjectAsync(request, ct);
    }

    public async Task RemoveAsync(string key, CancellationToken ct)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key
        };

        await s3.DeleteObjectAsync(request, ct);
    }

    public Task<string> GetDownloadUrlAsync(string key, string fileName, TimeSpan expiresIn)
    {
        var contentDisposition = new ContentDispositionHeaderValue("attachment") { FileNameStar = fileName };

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = timeProvider.GetUtcNow().Add(expiresIn).UtcDateTime,
            Protocol = new Uri(_options.Endpoint).Scheme == Uri.UriSchemeHttp ? Protocol.HTTP : Protocol.HTTPS,
            ResponseHeaderOverrides = { ContentDisposition = contentDisposition.ToString() }
        };

        return s3.GetPreSignedURLAsync(request);
    }
}
