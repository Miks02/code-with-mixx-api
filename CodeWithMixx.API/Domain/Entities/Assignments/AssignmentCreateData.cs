using CodeWithMixx.API.Domain.Entities.AssignmentFiles;

namespace CodeWithMixx.API.Domain.Entities.Assignments;

public record AssignmentCreateData
{
    public string Title { get; init; } = null!;
    public string Description { get; init; } = null!; 
    public DateTime DueDate { get; init; }
    public string AdminId { get; init; } = null!;
    public string StudentId { get; init; } = null!;
    public int SubjectId { get; init; }
    public bool AllowSubmissions { get; init; }
    
    public IReadOnlyList<AssignmentFileCreateData> Files { get; init; } = null!;
}