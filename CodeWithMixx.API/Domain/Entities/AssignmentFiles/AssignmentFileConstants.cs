namespace CodeWithMixx.API.Domain.Entities.AssignmentFiles;

public static class AssignmentFileConstants
{
    public const int MaxOriginalFileNameLength = 255;
    public const int MaxContentTypeLength = 100;
    public const long MaxSizeBytes = 25 * 1024 * 1024;

    public static readonly IReadOnlySet<string> AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".txt", ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp"
    };
}
