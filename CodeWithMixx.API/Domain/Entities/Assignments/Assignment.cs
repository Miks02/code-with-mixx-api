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

    public static Result<Assignment> Create(AssignmentCreateData data, DateTime utcNow)
    {
        var validationResult = ValidateCreate(data, utcNow);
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

        return Result<Assignment>.Success(newAssignment);
    }

    public Result<IReadOnlyList<AssignmentFile>> AddAssignmentFiles(IReadOnlyList<AssignmentFileCreateData> files)
    {
        var validationResult = ValidateFiles(files);
        
        if(!validationResult.IsSuccess)
            return Result<IReadOnlyList<AssignmentFile>>.Failure(validationResult.Errors[0]);
        
        var storageKeys = _assignmentFiles
            .Select(x => x.StorageKey)
            .ToHashSet();
        
        var addedFiles = new List<AssignmentFile>();
        
        foreach (var file in files)
        {
            var fileResult = AssignmentFile.Create(file);
            if (!fileResult.IsSuccess)
            {
                addedFiles.Clear();
                return Result<IReadOnlyList<AssignmentFile>>.Failure(fileResult.Errors[0]);
            }

            if (!storageKeys.Add(file.StorageKey))
            {
                addedFiles.Clear();
                return Result<IReadOnlyList<AssignmentFile>>.Failure(AssignmentError.DuplicateFileStorageKey(file.StorageKey));
            }
            
            addedFiles.Add(fileResult.Payload!);
        }
        
        _assignmentFiles.AddRange(addedFiles);

        return Result<IReadOnlyList<AssignmentFile>>.Success(_assignmentFiles);
    }

    private static Result ValidateCreate(AssignmentCreateData data, DateTime utcNow)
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

        if (data.DueDate.ToUniversalTime() <= utcNow.ToUniversalTime())
            return Result.Failure(AssignmentError.DueDateInPast());

        if (string.IsNullOrWhiteSpace(data.AdminId))
            return Result.Failure(AssignmentError.AdminRequired());

        if (string.IsNullOrWhiteSpace(data.StudentId))
            return Result.Failure(AssignmentError.StudentRequired());

        if (data.SubjectId <= 0)
            return Result.Failure(AssignmentError.InvalidSubject(data.SubjectId));
        
        return Result.Success();
    }

    private Result ValidateFiles(IReadOnlyList<AssignmentFileCreateData> files)
    {
        if (files.Count == 0)
            return Result.Success();
        
        if(files.Count + _assignmentFiles.Count > AssignmentConstants.MaxFilesCount)
            return Result.Failure(AssignmentError.TooManyFiles());

        var fileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        
        var existingNames = _assignmentFiles.Select(x => x.OriginalFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        
        if(files.Any(x => !fileNames.Add(x.OriginalFileName) || existingNames.Contains(x.OriginalFileName)))
            return Result.Failure(AssignmentError.DuplicatedFileName());

        return Result.Success();
    }

}