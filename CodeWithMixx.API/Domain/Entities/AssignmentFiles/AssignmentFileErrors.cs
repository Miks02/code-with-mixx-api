using CodeWithMixx.API.Common.Result;

namespace CodeWithMixx.API.Domain.Entities.AssignmentFiles;

public static class AssignmentFileError
{
    public static Error StorageKeyRequired()
        => new("AssignmentFile.StorageKeyRequired", "File storage key is required", ErrorType.Validation);

    public static Error FileNameRequired()
        => new("AssignmentFile.FileNameRequired", "File name is required", ErrorType.Validation);

    public static Error FileNameTooLong()
        => new("AssignmentFile.FileNameTooLong", $"File name cannot exceed {AssignmentFileConstants.MaxOriginalFileNameLength} characters", ErrorType.Validation);

    public static Error ContentTypeRequired()
        => new("AssignmentFile.ContentTypeRequired", "File content type is required", ErrorType.Validation);

    public static Error ContentTypeTooLong()
        => new("AssignmentFile.ContentTypeTooLong", $"File content type cannot exceed {AssignmentFileConstants.MaxContentTypeLength} characters", ErrorType.Validation);

    public static Error EmptyFile()
        => new("AssignmentFile.EmptyFile", "File cannot be empty", ErrorType.Validation);

    public static Error FileTooLarge()
        => new("AssignmentFile.FileTooLarge", $"File size cannot exceed {AssignmentFileConstants.MaxSizeBytes} bytes", ErrorType.Validation);

    public static Error UploaderRequired()
        => new("AssignmentFile.UploaderRequired", "File uploader is required", ErrorType.Validation);
}
