using AwesomeAssertions;
using CodeWithMixx.API.Common.Result;
using CodeWithMixx.API.Domain.Entities.AssignmentFiles;
using CodeWithMixx.API.Domain.Entities.Assignments;
using CodeWithMixx.API.Domain.Entities.SubmissionFiles;
using Xunit;

namespace CodeWithMixx.UnitTests.Domain.Entities.Assignments;

public class AssignmentTests
{
    private const string Title = "Domaći zadatak 1";
    private const string Description = "Implementirati povezanu listu u C-u.";
    private const string AdminId = "admin-user-id";
    private const string StudentId = "student-user-id";
    private const int SubjectId = 3;

    private static readonly DateTime UtcNow = new(2026, 11, 15, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime DueDate = new(2026, 11, 22, 23, 59, 0, DateTimeKind.Utc);

    private readonly Assignment _sut;

    public AssignmentTests()
    {
        _sut = Assignment.Create(CreateData(), UtcNow).Payload!;
    }

    [Fact]
    public void Create_WithValidData_ShouldSucceedAndMapValues()
    {
        var result = Assignment.Create(CreateData() with { AllowSubmissions = true }, UtcNow);

        result.IsSuccess.Should().BeTrue();
        var assignment = result.Payload!;
        assignment.Title.Should().Be(Title);
        assignment.Description.Should().Be(Description);
        assignment.DueDate.Should().Be(DueDate);
        assignment.AdminId.Should().Be(AdminId);
        assignment.StudentId.Should().Be(StudentId);
        assignment.SubjectId.Should().Be(SubjectId);
        assignment.AllowSubmissions.Should().BeTrue();
    }

    [Fact]
    public void Create_WithSubmissionsNotAllowed_ShouldMapFalse()
        => _sut.AllowSubmissions.Should().BeFalse();

    [Fact]
    public void Create_ShouldStartWithoutFiles()
    {
        _sut.AssignmentFiles.Should().BeEmpty();
        _sut.SubmissionFiles.Should().BeEmpty();
    }

    [Fact]
    public void Create_ShouldLeaveIdAndAuditFieldsUnset()
    {
        _sut.Id.Should().Be(0);
        _sut.CreatedAt.Should().Be(default);
        _sut.UpdatedAt.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Create_WithBlankTitle_ShouldReturnTitleRequired(string? title)
        => AssertFails(Assignment.Create(CreateData() with { Title = title! }, UtcNow), AssignmentError.TitleRequired());

    [Fact]
    public void Create_WithTitleAtMaxLength_ShouldSucceed()
        => Assignment.Create(CreateData() with { Title = new string('a', AssignmentConstants.MaxTitleLength) }, UtcNow)
            .IsSuccess.Should().BeTrue();

    [Fact]
    public void Create_WithTitleOverMaxLength_ShouldReturnTitleTooLong()
        => AssertFails(
            Assignment.Create(CreateData() with { Title = new string('a', AssignmentConstants.MaxTitleLength + 1) }, UtcNow),
            AssignmentError.TitleTooLong());

    [Fact]
    public void Create_WithPaddedTitleThatFitsAfterTrim_ShouldSucceed()
        => Assignment.Create(CreateData() with { Title = $"  {new string('a', AssignmentConstants.MaxTitleLength)}  " }, UtcNow)
            .IsSuccess.Should().BeTrue();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Create_WithBlankDescription_ShouldReturnDescriptionRequired(string? description)
        => AssertFails(Assignment.Create(CreateData() with { Description = description! }, UtcNow), AssignmentError.DescriptionRequired());

    [Fact]
    public void Create_WithDescriptionAtMaxLength_ShouldSucceed()
        => Assignment.Create(CreateData() with { Description = new string('a', AssignmentConstants.MaxDescriptionLength) }, UtcNow)
            .IsSuccess.Should().BeTrue();

    [Fact]
    public void Create_WithDescriptionOverMaxLength_ShouldReturnDescriptionTooLong()
        => AssertFails(
            Assignment.Create(CreateData() with { Description = new string('a', AssignmentConstants.MaxDescriptionLength + 1) }, UtcNow),
            AssignmentError.DescriptionTooLong());

    [Fact]
    public void Create_WithPaddedDescriptionThatFitsAfterTrim_ShouldSucceed()
        => Assignment.Create(CreateData() with { Description = $"  {new string('a', AssignmentConstants.MaxDescriptionLength)}  " }, UtcNow)
            .IsSuccess.Should().BeTrue();

    [Fact]
    public void Create_WithDefaultDueDate_ShouldReturnDueDateRequired()
        => AssertFails(Assignment.Create(CreateData() with { DueDate = default }, UtcNow), AssignmentError.DueDateRequired());

    [Fact]
    public void Create_WithDueDateEqualToNow_ShouldReturnDueDateInPast()
        => AssertFails(Assignment.Create(CreateData() with { DueDate = UtcNow }, UtcNow), AssignmentError.DueDateInPast());

    [Fact]
    public void Create_WithDueDateInPast_ShouldReturnDueDateInPast()
        => AssertFails(Assignment.Create(CreateData() with { DueDate = UtcNow.AddDays(-1) }, UtcNow), AssignmentError.DueDateInPast());

    [Fact]
    public void Create_WithDueDateJustAfterNow_ShouldSucceed()
        => Assignment.Create(CreateData() with { DueDate = UtcNow.AddTicks(1) }, UtcNow).IsSuccess.Should().BeTrue();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankAdmin_ShouldReturnAdminRequired(string? adminId)
        => AssertFails(Assignment.Create(CreateData() with { AdminId = adminId! }, UtcNow), AssignmentError.AdminRequired());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankStudent_ShouldReturnStudentRequired(string? studentId)
        => AssertFails(Assignment.Create(CreateData() with { StudentId = studentId! }, UtcNow), AssignmentError.StudentRequired());

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Create_WithNonPositiveSubjectId_ShouldReturnInvalidSubject(int subjectId)
        => AssertFails(Assignment.Create(CreateData() with { SubjectId = subjectId }, UtcNow), AssignmentError.InvalidSubject(subjectId));

    [Fact]
    public void Create_WithEverythingInvalid_ShouldReportTitleFirst()
        => AssertFails(Assignment.Create(new AssignmentCreateData(), UtcNow), AssignmentError.TitleRequired());

    [Fact]
    public void Create_WithBlankDescriptionAndPastDueDate_ShouldReportDescriptionFirst()
        => AssertFails(
            Assignment.Create(CreateData() with { Description = "", DueDate = UtcNow.AddDays(-1) }, UtcNow),
            AssignmentError.DescriptionRequired());

    [Fact]
    public void Create_WithPastDueDateAndBlankAdmin_ShouldReportDueDateFirst()
        => AssertFails(
            Assignment.Create(CreateData() with { DueDate = UtcNow.AddDays(-1), AdminId = "" }, UtcNow),
            AssignmentError.DueDateInPast());

    [Fact]
    public void AddAssignmentFiles_WithEmptyList_ShouldSucceedWithoutAddingFiles()
    {
        var result = _sut.AddAssignmentFiles([]);

        result.IsSuccess.Should().BeTrue();
        _sut.AssignmentFiles.Should().BeEmpty();
    }

    [Fact]
    public void AddAssignmentFiles_WithValidFiles_ShouldAddAndMapFiles()
    {
        var files = new[] { FileData(1), FileData(2) };

        var result = _sut.AddAssignmentFiles(files);

        result.IsSuccess.Should().BeTrue();
        _sut.AssignmentFiles.Should().HaveCount(2);
        _sut.AssignmentFiles.Select(f => f.StorageKey).Should().Equal(files.Select(f => f.StorageKey));
        _sut.AssignmentFiles.Select(f => f.OriginalFileName).Should().Equal(files.Select(f => f.OriginalFileName));
        _sut.AssignmentFiles.First().ContentType.Should().Be(files[0].ContentType);
        _sut.AssignmentFiles.First().SizeBytes.Should().Be(files[0].SizeBytes);
        _sut.AssignmentFiles.First().UploadedByUserId.Should().Be(AdminId);
    }

    [Fact]
    public void AddAssignmentFiles_ShouldReturnAddedFiles()
    {
        var result = _sut.AddAssignmentFiles([FileData(1), FileData(2)]);

        result.Payload.Should().BeEquivalentTo(_sut.AssignmentFiles);
    }

    [Fact]
    public void AddAssignmentFiles_WithMaxFilesCount_ShouldSucceed()
    {
        var files = Enumerable.Range(1, AssignmentConstants.MaxFilesCount).Select(FileData).ToList();

        _sut.AddAssignmentFiles(files).IsSuccess.Should().BeTrue();
        _sut.AssignmentFiles.Should().HaveCount(AssignmentConstants.MaxFilesCount);
    }

    [Fact]
    public void AddAssignmentFiles_WithTooManyFiles_ShouldReturnTooManyFilesAndAddNothing()
    {
        var files = Enumerable.Range(1, AssignmentConstants.MaxFilesCount + 1).Select(FileData).ToList();

        AssertFails(_sut.AddAssignmentFiles(files), AssignmentError.TooManyFiles());
        _sut.AssignmentFiles.Should().BeEmpty();
    }

    [Fact]
    public void AddAssignmentFiles_WithDuplicateFileNames_ShouldReturnDuplicatedFileNameAndAddNothing()
    {
        var files = new[] { FileData(1), FileData(2) with { OriginalFileName = FileData(1).OriginalFileName } };

        AssertFails(_sut.AddAssignmentFiles(files), AssignmentError.DuplicatedFileName());
        _sut.AssignmentFiles.Should().BeEmpty();
    }

    [Fact]
    public void AddAssignmentFiles_WithFileNamesDifferingOnlyInCase_ShouldReturnDuplicatedFileName()
    {
        var files = new[]
        {
            FileData(1) with { OriginalFileName = "Zadatak.pdf" },
            FileData(2) with { OriginalFileName = "ZADATAK.PDF" }
        };

        AssertFails(_sut.AddAssignmentFiles(files), AssignmentError.DuplicatedFileName());
    }

    [Fact]
    public void AddAssignmentFiles_WithDuplicateStorageKeysInBatch_ShouldReturnDuplicateFileStorageKey()
    {
        var files = new[] { FileData(1), FileData(2) with { StorageKey = FileData(1).StorageKey } };

        AssertFails(_sut.AddAssignmentFiles(files), AssignmentError.DuplicateFileStorageKey(FileData(1).StorageKey));
    }

    [Fact]
    public void AddAssignmentFiles_WithStorageKeyOfExistingFile_ShouldReturnDuplicateFileStorageKey()
    {
        _sut.AddAssignmentFiles([FileData(1)]);

        var result = _sut.AddAssignmentFiles([FileData(2) with { StorageKey = FileData(1).StorageKey }]);

        AssertFails(result, AssignmentError.DuplicateFileStorageKey(FileData(1).StorageKey));
        _sut.AssignmentFiles.Should().ContainSingle();
    }

    [Fact]
    public void AddAssignmentFiles_WithInvalidFile_ShouldReturnFileErrorAndAddNothing()
    {
        AssertFails(_sut.AddAssignmentFiles([FileData(1) with { SizeBytes = 0 }]), AssignmentFileError.EmptyFile());
        _sut.AssignmentFiles.Should().BeEmpty();
    }

    [Fact]
    public void AddAssignmentFiles_CalledTwice_ShouldAppendFiles()
    {
        _sut.AddAssignmentFiles([FileData(1)]);

        var result = _sut.AddAssignmentFiles([FileData(2)]);

        result.IsSuccess.Should().BeTrue();
        _sut.AssignmentFiles.Select(f => f.StorageKey).Should().Equal(FileData(1).StorageKey, FileData(2).StorageKey);
    }

    [Fact]
    public void AddAssignmentFiles_WithInvalidFileAfterValidOnes_ShouldAddNothing()
    {
        var files = new[] { FileData(1), FileData(2), FileData(3) with { SizeBytes = 0 } };

        AssertFails(_sut.AddAssignmentFiles(files), AssignmentFileError.EmptyFile());
        _sut.AssignmentFiles.Should().BeEmpty();
    }

    [Fact]
    public void AddAssignmentFiles_WithDuplicateStorageKeyAfterValidOnes_ShouldAddNothing()
    {
        var files = new[] { FileData(1), FileData(2), FileData(3) with { StorageKey = FileData(1).StorageKey } };

        AssertFails(_sut.AddAssignmentFiles(files), AssignmentError.DuplicateFileStorageKey(FileData(1).StorageKey));
        _sut.AssignmentFiles.Should().BeEmpty();
    }

    [Fact]
    public void AddAssignmentFiles_WhenTotalWithExistingFilesExceedsMax_ShouldReturnTooManyFilesAndKeepExisting()
    {
        var existingCount = AssignmentConstants.MaxFilesCount - 1;
        _sut.AddAssignmentFiles(Enumerable.Range(1, existingCount).Select(FileData).ToList());

        var result = _sut.AddAssignmentFiles([FileData(existingCount + 1), FileData(existingCount + 2)]);

        AssertFails(result, AssignmentError.TooManyFiles());
        _sut.AssignmentFiles.Should().HaveCount(existingCount);
    }

    [Fact]
    public void AddAssignmentFiles_WhenTotalWithExistingFilesEqualsMax_ShouldSucceed()
    {
        var existingCount = AssignmentConstants.MaxFilesCount - 2;
        _sut.AddAssignmentFiles(Enumerable.Range(1, existingCount).Select(FileData).ToList());

        var result = _sut.AddAssignmentFiles([FileData(existingCount + 1), FileData(existingCount + 2)]);

        result.IsSuccess.Should().BeTrue();
        _sut.AssignmentFiles.Should().HaveCount(AssignmentConstants.MaxFilesCount);
    }

    [Fact]
    public void AddAssignmentFiles_WithFileNameOfExistingFile_ShouldReturnDuplicatedFileNameAndKeepExisting()
    {
        _sut.AddAssignmentFiles([FileData(1)]);

        var result = _sut.AddAssignmentFiles([FileData(2) with { OriginalFileName = FileData(1).OriginalFileName }]);

        AssertFails(result, AssignmentError.DuplicatedFileName());
        _sut.AssignmentFiles.Should().ContainSingle();
    }

    [Fact]
    public void AddAssignmentFiles_WithFileNameOfExistingFileInDifferentCase_ShouldReturnDuplicatedFileName()
    {
        _sut.AddAssignmentFiles([FileData(1) with { OriginalFileName = "Zadatak.pdf" }]);

        var result = _sut.AddAssignmentFiles([FileData(2) with { OriginalFileName = "ZADATAK.PDF" }]);

        AssertFails(result, AssignmentError.DuplicatedFileName());
    }

    [Fact]
    public void AssignmentFiles_ShouldNotBeMutableList()
        => _sut.AssignmentFiles.Should().NotBeAssignableTo<List<AssignmentFile>>();

    [Fact]
    public void SubmissionFiles_ShouldNotBeMutableList()
        => _sut.SubmissionFiles.Should().NotBeAssignableTo<List<SubmissionFile>>();

    private static AssignmentCreateData CreateData() => new()
    {
        Title = Title,
        Description = Description,
        DueDate = DueDate,
        AdminId = AdminId,
        StudentId = StudentId,
        SubjectId = SubjectId,
        AllowSubmissions = false
    };

    private static AssignmentFileCreateData FileData(int index) => new()
    {
        StorageKey = $"assignments/1/file-{index}/",
        OriginalFileName = $"Zadatak {index}.pdf",
        ContentType = "application/pdf",
        SizeBytes = 1024 * index,
        UploadedByUserId = AdminId
    };

    private static void AssertFails<T>(API.Common.Results.Result<T> result, Error expected)
    {
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().ContainSingle().Which.Should().Be(expected);
    }
}
