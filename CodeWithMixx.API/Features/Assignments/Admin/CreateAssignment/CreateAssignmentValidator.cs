using CodeWithMixx.API.Common.Interfaces;
using CodeWithMixx.API.Domain.Entities.AssignmentFiles;
using CodeWithMixx.API.Domain.Entities.Assignments;
using FluentValidation;

namespace CodeWithMixx.API.Features.Assignments.Admin.CreateAssignment;

public class CreateAssignmentValidator : AbstractValidator<CreateAssignmentRequest>
{
    public CreateAssignmentValidator(IUserClock clock)
    {
        var now = clock.LocalNow;
        
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(AssignmentConstants.MaxTitleLength)
            .WithMessage($"Title must be less than {AssignmentConstants.MaxTitleLength} characters.");
        
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(AssignmentConstants.MaxDescriptionLength)
            .WithMessage($"Description must be less than {AssignmentConstants.MaxDescriptionLength} characters.");
        
        RuleFor(x => x.DueDate.UtcDateTime)
            .NotEmpty().WithMessage("Due date is required.")
            .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future.");
        
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("Student ID is required.");
        
        RuleFor(x => x.SubjectId)
            .NotEmpty().WithMessage("Subject ID is required.")
            .GreaterThan(0).WithMessage("Subject ID is not valid");

        RuleFor(x => x.AssignmentFiles)
            .Must(files => files is null || files.Count <= AssignmentConstants.MaxFilesCount)
            .WithMessage($"Assignment cannot have more than {AssignmentConstants.MaxFilesCount} files.")
            .Must(files => files is null || files.Sum(f => f.Length) <= AssignmentConstants.MaxTotalFilesSizeBytes)
            .WithMessage(
                $"Total size of files cannot exceed {AssignmentConstants.MaxTotalFilesSizeBytes / (1024 * 1024)} MB.");
          

        RuleForEach(x => x.AssignmentFiles).ChildRules(file =>
        {
            file.RuleFor(f => f.FileName)
                .NotEmpty().WithMessage("File name is required.")
                .MaximumLength(AssignmentFileConstants.MaxOriginalFileNameLength)
                .WithMessage($"File name cannot exceed {AssignmentFileConstants.MaxOriginalFileNameLength} characters.")
                .Must(name => AssignmentFileConstants.AllowedExtensions.Contains(Path.GetExtension(name)))
                .WithMessage($"File type is not allowed. Allowed extensions: {string.Join(", ", AssignmentFileConstants.AllowedExtensions)}.");

            file.RuleFor(f => f.ContentType)
                .NotEmpty().WithMessage("File content type is required.")
                .MaximumLength(AssignmentFileConstants.MaxContentTypeLength)
                .WithMessage($"File content type cannot exceed {AssignmentFileConstants.MaxContentTypeLength} characters.");

            file.RuleFor(f => f.Length)
                .GreaterThan(0).WithMessage("File cannot be empty.")
                .LessThanOrEqualTo(AssignmentFileConstants.MaxSizeBytes)
                .WithMessage($"File size cannot exceed {AssignmentFileConstants.MaxSizeBytes / (1024 * 1024)} MB.");
        });
    }
}
