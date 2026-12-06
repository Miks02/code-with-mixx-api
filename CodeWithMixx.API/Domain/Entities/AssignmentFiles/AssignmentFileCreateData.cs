namespace CodeWithMixx.API.Domain.Entities.AssignmentFiles;

public class AssignmentFileCreateData
{
    public string StorageKey { get; private set; } = null!;
    public string OriginalFileName { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public long SizeBytes { get; private set; }
    
    public string UploadedByUserId { get; private set; } = null!;
}