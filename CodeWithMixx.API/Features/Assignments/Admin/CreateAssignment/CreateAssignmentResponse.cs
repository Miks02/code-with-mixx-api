namespace CodeWithMixx.API.Features.Assignments.Admin.CreateAssignment;

public record CreateAssignmentResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = null!;
    public string Description { get; init; } = null!;
    public DateTime CreatedAt { get; init; }
    public DateTime DueDate { get; init; }
    public IReadOnlyList<AssignmentFileItem> AssignmentFiles { get; init; } = [];

    public record AssignmentFileItem
    {
        public int Id { get; init; }
        public int AssignmentId { get; init; }
        public string FileName { get; init; } = null!;
        public string StorageKey { get; init; } = null!;
        public string ContentType { get; init; } = null!;
        public long SizeBytes { get; init; }
    }
};