namespace CodeWithMixx.API.Domain.Entities.AssignmentFiles;

public record AssignmentFileCreateData
{
    public string StorageKey { get; init; } = null!;
    public string OriginalFileName { get; init; } = null!;
    public string ContentType { get; init; } = null!;
    public long SizeBytes { get; init; }
    
    public string UploadedByUserId { get; init; } = null!;
}