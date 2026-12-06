using CodeWithMixx.API.Common.Results;
using CodeWithMixx.API.Domain.Entities.Admins;
using CodeWithMixx.API.Domain.Entities.AssignmentFiles;
using CodeWithMixx.API.Domain.Entities.Students;
using CodeWithMixx.API.Domain.Entities.SubmissionFiles;
using CodeWithMixx.API.Domain.Entities.Subjects;

namespace CodeWithMixx.API.Domain.Entities.Assignments;

public class Assignment : IAuditable
{
    public int Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!; 
    public DateTime DueDate { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; } 

    public string AdminId { get; private set; } = null!;
    public Admin Admin { get; private set; } = null!;
    
    public string StudentId { get; private set; } = null!;
    public Student Student { get; private set; } = null!;
    
    public int SubjectId { get; private set; }
    public Subject Subject { get; private set; } = null!;
    
    public bool AllowSubmissions { get; private set; }

    private readonly List<AssignmentFile> _assignmentFiles = [];
    public IReadOnlyCollection<AssignmentFile> AssignmentFiles => _assignmentFiles.AsReadOnly();

    private readonly List<SubmissionFile> _submissionFiles = [];
    public IReadOnlyCollection<SubmissionFile> SubmissionFiles => _submissionFiles.AsReadOnly();
    
    private Assignment() {}

    public static Result<Assignment> Create(AssignmentCreateData data, DateOnly today)
    {
        var validationResult = ValidateCreate(data, today);
        if (!validationResult.IsSuccess)
            return Result<Assignment>.Failure(validationResult.Errors[0]);
        
        var newAssignment = new Assignment
        {
            Title = data.Title,
            Description = data.Description,
            AllowSubmissions = data.AllowSubmissions,
            DueDate = data.DueDate,
            SubjectId = data.SubjectId,
            AdminId = data.AdminId,
            StudentId = data.StudentId,
        };

        var addAssignmentFilesResult = newAssignment.AddAssignmentFiles(data.Files);
        
        if(!addAssignmentFilesResult.IsSuccess)
            return Result<Assignment>.Failure(addAssignmentFilesResult.Errors[0]);

        return Result<Assignment>.Success(new Assignment());
    }

    private Result AddAssignmentFiles(IReadOnlyList<AssignmentFileCreateData> files)
    {
        var storageKeys = new HashSet<string>();
        
        foreach (var file in files)
        {
            var fileResult = AssignmentFile.Create(file);
            if (!fileResult.IsSuccess)
                return fileResult;

            if (!storageKeys.Add(file.StorageKey))
                return Result.Failure(AssignmentError.DuplicateFileStorageKey(file.StorageKey));
            
            _assignmentFiles.Add(fileResult.Payload!);
        }

        return Result.Success();
    }

    private static Result ValidateCreate(AssignmentCreateData data, DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(data.Title))
            return Result.Failure(AssignmentError.TitleRequired());

        if (data.Title.Trim().Length > AssignmentConstants.MaxTitleLength)
            return Result.Failure(AssignmentError.TitleTooLong());

        if (string.IsNullOrWhiteSpace(data.Description))
            return Result.Failure(AssignmentError.DescriptionRequired());

        if (data.Description.Trim().Length > AssignmentConstants.MaxDescriptionLength)
            return Result.Failure(AssignmentError.DescriptionTooLong());

        if (data.DueDate == default)
            return Result.Failure(AssignmentError.DueDateRequired());

        if (DateOnly.FromDateTime(data.DueDate) < today)
            return Result.Failure(AssignmentError.DueDateInPast());

        if (string.IsNullOrWhiteSpace(data.AdminId))
            return Result.Failure(AssignmentError.AdminRequired());

        if (string.IsNullOrWhiteSpace(data.StudentId))
            return Result.Failure(AssignmentError.StudentRequired());

        if (data.SubjectId <= 0)
            return Result.Failure(AssignmentError.InvalidSubject(data.SubjectId));

        var files = data.Files;

        if (files.Count > AssignmentConstants.MaxFilesCount)
            return Result.Failure(AssignmentError.TooManyFiles());
        
        return Result.Success();
    }

}