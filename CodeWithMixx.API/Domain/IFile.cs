using CodeWithMixx.API.Domain.Entities.Users;

namespace CodeWithMixx.API.Domain;

public interface IFile : IAuditable
{
    public int Id { get; }
    public string OriginalFileName { get; }
    public string ContentType { get; }
    public double SizeBytes { get; }

    public string UploadedByUserId { get; }
    public User User { get; }
}
