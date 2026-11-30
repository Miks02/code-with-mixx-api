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

    private readonly List<AssignmentFile> _assignmentFiles = [];
    public IReadOnlyCollection<AssignmentFile> AssignmentFiles => _assignmentFiles.AsReadOnly();

    private readonly List<SubmissionFile> _submissionFiles = [];
    public IReadOnlyCollection<SubmissionFile> SubmissionFiles => _submissionFiles.AsReadOnly();
    
    private Assignment() {}
}