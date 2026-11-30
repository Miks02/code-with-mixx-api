using CodeWithMixx.API.Domain.Entities.Users;

namespace CodeWithMixx.API.Domain;

public interface IFile : IAuditable
{
    public int Id { get; }
    public string StorageKey { get; }
    public string OriginalFileName { get; }
    public string ContentType { get; }
    public long SizeBytes { get; }

    public string UploadedByUserId { get; }
    public User User { get; }
}
