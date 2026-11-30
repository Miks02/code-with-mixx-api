using CodeWithMixx.API.Domain.Entities.Assignments;
using CodeWithMixx.API.Domain.Entities.Users;

namespace CodeWithMixx.API.Domain.Entities.AssignmentFiles;

public class AssignmentFile : IFile
{
    public int Id { get; private set; }
    public string StorageKey { get; private set; } = null!;
    public string OriginalFileName { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public long SizeBytes { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public string UploadedByUserId { get; private set; } = null!;
    public User User { get; private set; } = null!;

    public int AssignmentId { get; private set; }
    public Assignment Assignment { get; private set; } = null!;

    private AssignmentFile() {}
}
