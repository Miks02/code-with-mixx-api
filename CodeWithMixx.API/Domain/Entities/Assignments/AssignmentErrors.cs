using CodeWithMixx.API.Common.Result;

namespace CodeWithMixx.API.Domain.Entities.Assignments;

public static class AssignmentError
{
    public static Error TitleRequired()
        => new("Assignment.TitleRequired", "Assignment title is required", ErrorType.Validation);

    public static Error TitleTooLong()
        => new("Assignment.TitleTooLong", $"Assignment title cannot exceed {AssignmentConstants.MaxTitleLength} characters", ErrorType.Validation);

    public static Error DescriptionRequired()
        => new("Assignment.DescriptionRequired", "Assignment description is required", ErrorType.Validation);

    public static Error DescriptionTooLong()
        => new("Assignment.DescriptionTooLong", $"Assignment description cannot exceed {AssignmentConstants.MaxDescriptionLength} characters", ErrorType.Validation);

    public static Error DueDateRequired()
        => new("Assignment.DueDateRequired", "Assignment due date is required", ErrorType.Validation);

    public static Error DueDateInPast()
        => new("Assignment.DueDateInPast", "Assignment due date cannot be in the past", ErrorType.Validation);

    public static Error AdminRequired()
        => new("Assignment.AdminRequired", "Assignment admin is required", ErrorType.Validation);

    public static Error StudentRequired()
        => new("Assignment.StudentRequired", "Assignment student is required", ErrorType.Validation);

    public static Error InvalidSubject(int subjectId)
        => new("Assignment.InvalidSubject", $"Subject identifier '{subjectId}' is not valid", ErrorType.Validation);

    public static Error TooManyFiles()
        => new("Assignment.TooManyFiles", $"Assignment cannot have more than {AssignmentConstants.MaxFilesCount} files", ErrorType.Validation);

    public static Error DuplicateFileStorageKey(string storageKey)
        => new("Assignment.DuplicateFileStorageKey", $"File with storage key '{storageKey}' is provided more than once", ErrorType.Validation);
    
    public static Error DuplicatedFileName()
        => new("Assignment.DuplicateFileName", "Multiple files with the same name are not allowed", ErrorType.Validation);
}
