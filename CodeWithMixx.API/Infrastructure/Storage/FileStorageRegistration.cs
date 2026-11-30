using Amazon.Runtime;
using Amazon.S3;
using CodeWithMixx.API.Common.Interfaces;
using Microsoft.Extensions.Options;

namespace CodeWithMixx.API.Infrastructure.Storage;

public static class FileStorageRegistration
{
    public static void AddFileStorage(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));

        services.AddSingleton<IAmazonS3>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<StorageOptions>>().Value;

            if (string.IsNullOrWhiteSpace(options.Endpoint) ||
                string.IsNullOrWhiteSpace(options.BucketName) ||
                string.IsNullOrWhiteSpace(options.AccessKey) ||
                string.IsNullOrWhiteSpace(options.SecretKey))
                throw new InvalidOperationException("File storage is not configured.");

            var config = new AmazonS3Config
            {
                ServiceURL = options.Endpoint,
                AuthenticationRegion = options.Region,
                ForcePathStyle = options.ForcePathStyle,
                RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
            };

            return new AmazonS3Client(new BasicAWSCredentials(options.AccessKey, options.SecretKey), config);
        });

        services.AddScoped<IFileService, S3FileService>();
    }
}
