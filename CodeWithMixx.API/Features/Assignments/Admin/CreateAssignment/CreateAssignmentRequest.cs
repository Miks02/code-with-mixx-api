using Microsoft.AspNetCore.Mvc;

namespace CodeWithMixx.API.Features.Assignments.Admin.CreateAssignment;

public record CreateAssignmentRequest
{
    public string Title { get; init; } = null!;
    public string Description { get; init; } = null!;
    public string StudentId { get; init; } = null!;
    public int SubjectId { get; init; }
    public bool AllowSubmissions { get; init; }
    public DateTimeOffset DueDate { get; init; }
    public IReadOnlyList<IFormFile> AssignmentFiles { get; init; } = null!;
};