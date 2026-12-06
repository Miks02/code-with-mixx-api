using CodeWithMixx.API.Common.Results;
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
    
    public static Result<AssignmentFile> Create(AssignmentFileCreateData data)
    {
        var validationResult = Validate(data);
        if(!validationResult.IsSuccess) 
            return Result<AssignmentFile>.Failure(validationResult.Errors[0]);

        var newFile = new AssignmentFile
        {
            StorageKey = data.StorageKey,
            OriginalFileName = data.OriginalFileName,
            ContentType = data.ContentType,
            SizeBytes = data.SizeBytes,
            UploadedByUserId = data.UploadedByUserId,
        };

        return Result<AssignmentFile>.Success(newFile);
    }
    
    private static Result Validate(AssignmentFileCreateData file)
    {
        if (string.IsNullOrWhiteSpace(file.StorageKey))
            return Result.Failure(AssignmentFileError.StorageKeyRequired());

        if (string.IsNullOrWhiteSpace(file.OriginalFileName))
            return Result.Failure(AssignmentFileError.FileNameRequired());

        if (file.OriginalFileName.Trim().Length > AssignmentFileConstants.MaxOriginalFileNameLength)
            return Result.Failure(AssignmentFileError.FileNameTooLong());

        if (string.IsNullOrWhiteSpace(file.ContentType))
            return Result.Failure(AssignmentFileError.ContentTypeRequired());

        if (file.ContentType.Trim().Length > AssignmentFileConstants.MaxContentTypeLength)
            return Result.Failure(AssignmentFileError.ContentTypeTooLong());

        if (file.SizeBytes <= 0)
            return Result.Failure(AssignmentFileError.EmptyFile());

        if (file.SizeBytes > AssignmentFileConstants.MaxSizeBytes)
            return Result.Failure(AssignmentFileError.FileTooLarge());

        if (string.IsNullOrWhiteSpace(file.UploadedByUserId))
            return Result.Failure(AssignmentFileError.UploaderRequired());

        return Result.Success();
    }
}
