using CodeWithMixx.API.Domain.Entities.AssignmentFiles;

namespace CodeWithMixx.API.Domain.Entities.Assignments;

public record AssignmentCreateData
{
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!; 
    public DateTime DueDate { get; private set; }
    public string AdminId { get; private set; } = null!;
    public string StudentId { get; private set; } = null!;
    public int SubjectId { get; private set; }
    public bool AllowSubmissions { get; private set; }
    
    public IReadOnlyList<AssignmentFileCreateData> Files { get; private set; } = null!;
}