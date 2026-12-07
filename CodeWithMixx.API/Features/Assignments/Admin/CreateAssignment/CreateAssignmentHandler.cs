using CodeWithMixx.API.Common.Interfaces;
using CodeWithMixx.API.Common.Results;
using CodeWithMixx.API.Domain.Entities.AssignmentFiles;
using CodeWithMixx.API.Domain.Entities.Assignments;
using CodeWithMixx.API.Domain.Entities.Students;
using CodeWithMixx.API.Domain.Entities.Subjects;
using CodeWithMixx.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeWithMixx.API.Features.Assignments.Admin.CreateAssignment;

public class CreateAssignmentHandler(
    AppDbContext context,
    IUserProvider userProvider,
    IFileService fileService,
    ILogger<CreateAssignmentHandler> logger) : IHandler<CreateAssignmentRequest, Result<CreateAssignmentResponse>>
{
    public async Task<Result<CreateAssignmentResponse>> HandleAsync(
        CreateAssignmentRequest request,
        CancellationToken ct = default)
    {
        var adminId = userProvider.GetUserId();
        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        if(!await context.Students.AnyAsync(s => s.UserId == request.StudentId, ct))
            return Result<CreateAssignmentResponse>.Failure(StudentError.NotFound(request.StudentId));
        
        if(!await context.Subjects.AnyAsync(s => s.Id == request.SubjectId, ct))
            return Result<CreateAssignmentResponse>.Failure(SubjectError.NotFound(request.SubjectId));

        var assignmentCreateData = new AssignmentCreateData
        {
            Title = request.Title,
            Description = request.Description,
            AdminId = adminId,
            AllowSubmissions = request.AllowSubmissions,
            StudentId = request.StudentId,
            SubjectId = request.SubjectId,
            DueDate = request.DueDate.UtcDateTime,
        };

        var createAssignmentResult = Assignment.Create(assignmentCreateData, DateTime.UtcNow);

        if(!createAssignmentResult.IsSuccess) 
            return Result<CreateAssignmentResponse>.Failure(createAssignmentResult.Errors[0]);

        context.Assignments.Add(createAssignmentResult.Payload!);
        await context.SaveChangesAsync(ct);
        
        var newAssignment = createAssignmentResult.Payload!;

        if (request.AssignmentFiles.Count < 1)
        {
            return Result<CreateAssignmentResponse>.Success(new CreateAssignmentResponse
            {
                Id = newAssignment.Id,
                CreatedAt = newAssignment.CreatedAt,
                Description = newAssignment.Description,
                Title = newAssignment.Title,
                DueDate = newAssignment.DueDate
            });
        }
        
        var assignmentFiles = request.AssignmentFiles
            .Select(f => new AssignmentFileCreateData
            {
                UploadedByUserId = adminId,
                OriginalFileName = f.FileName,
                StorageKey = $"assignments/{newAssignment.Id}/{Guid.NewGuid()}/",
                SizeBytes = f.Length,
                ContentType = f.ContentType
            })
            .ToList();
 
        var assignmentFilesResult = newAssignment.AddAssignmentFiles(assignmentFiles);
        
        if(!assignmentFilesResult.IsSuccess)
            return Result<CreateAssignmentResponse>.Failure(assignmentFilesResult.Errors[0]);

        await context.SaveChangesAsync(ct);

        var addedFiles = new HashSet<string>();
        
        try
        {
            foreach (var file in request.AssignmentFiles)
            {
                var storageKey = assignmentFilesResult.Payload!
                    .SingleOrDefault(x => x.OriginalFileName == file.FileName)?.StorageKey;
                
                await using var stream = file.OpenReadStream();
                await fileService.UploadAsync(storageKey!, stream, file.ContentType, ct);

                addedFiles.Add(storageKey!);
            }
        }
        catch (Exception ex)
        {
            int removedCount = 0;
            logger.LogError(ex, "An exception has occured while trying to upload assignment files");
            try
            {
                foreach (var key in addedFiles)
                {
                    await fileService.RemoveAsync(key, ct);
                    removedCount++; 
                }
            }
            catch (Exception cleanupEx)
            {
                logger.LogError(cleanupEx, "An exception has occured while trying to remove the assignment file");
            }
            
            if(removedCount > 0) 
                logger.LogInformation("Successfully removed {Count} assignment files", removedCount);
            throw;
        }
     

        var response = new CreateAssignmentResponse
        {
            Id = newAssignment.Id,
            Title = newAssignment.Title,
            Description = newAssignment.Description,
            CreatedAt = newAssignment.CreatedAt,
            DueDate = newAssignment.DueDate,
            AssignmentFiles = newAssignment.AssignmentFiles.Select(f => new CreateAssignmentResponse.AssignmentFileItem
            {
                Id = f.Id,
                AssignmentId = f.AssignmentId,
                FileName = f.OriginalFileName,
                StorageKey = f.StorageKey,
                ContentType = f.ContentType,
                SizeBytes = f.SizeBytes
            })
            .ToList()
        };
        
        return Result<CreateAssignmentResponse>.Success(response);
    }
}