using AwesomeAssertions;
using CodeWithMixx.API.Common.Result;
using CodeWithMixx.API.Domain.Entities.AssignmentFiles;
using Xunit;

namespace CodeWithMixx.UnitTests.Domain.Entities.AssignmentFiles;

public class AssignmentFileTests
{
    private const string StorageKey = "assignments/1/3f2b8c1e-6d4a-4f3e-9b7a-2c1d0e9f8a7b/";
    private const string FileName = "Zadatak 1.pdf";
    private const string ContentType = "application/pdf";
    private const long SizeBytes = 2 * 1024 * 1024;
    private const string UploaderId = "admin-user-id";

    private readonly AssignmentFile _sut;

    public AssignmentFileTests()
    {
        _sut = AssignmentFile.Create(CreateData()).Payload!;
    }

    [Fact]
    public void Create_WithValidData_ShouldSucceedAndMapValues()
    {
        var result = AssignmentFile.Create(CreateData());

        result.IsSuccess.Should().BeTrue();
        var file = result.Payload!;
        file.StorageKey.Should().Be(StorageKey);
        file.OriginalFileName.Should().Be(FileName);
        file.ContentType.Should().Be(ContentType);
        file.SizeBytes.Should().Be(SizeBytes);
        file.UploadedByUserId.Should().Be(UploaderId);
    }

    [Fact]
    public void Create_ShouldLeaveIdAssignmentAndAuditFieldsUnset()
    {
        _sut.Id.Should().Be(0);
        _sut.AssignmentId.Should().Be(0);
        _sut.CreatedAt.Should().Be(default);
        _sut.UpdatedAt.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Create_WithBlankStorageKey_ShouldReturnStorageKeyRequired(string? storageKey)
        => AssertFails(AssignmentFile.Create(CreateData() with { StorageKey = storageKey! }), AssignmentFileError.StorageKeyRequired());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Create_WithBlankFileName_ShouldReturnFileNameRequired(string? fileName)
        => AssertFails(AssignmentFile.Create(CreateData() with { OriginalFileName = fileName! }), AssignmentFileError.FileNameRequired());

    [Fact]
    public void Create_WithFileNameAtMaxLength_ShouldSucceed()
        => AssignmentFile.Create(CreateData() with { OriginalFileName = new string('a', AssignmentFileConstants.MaxOriginalFileNameLength) })
            .IsSuccess.Should().BeTrue();

    [Fact]
    public void Create_WithFileNameOverMaxLength_ShouldReturnFileNameTooLong()
        => AssertFails(
            AssignmentFile.Create(CreateData() with { OriginalFileName = new string('a', AssignmentFileConstants.MaxOriginalFileNameLength + 1) }),
            AssignmentFileError.FileNameTooLong());

    [Fact]
    public void Create_WithPaddedFileNameThatFitsAfterTrim_ShouldSucceed()
        => AssignmentFile.Create(CreateData() with { OriginalFileName = $"  {new string('a', AssignmentFileConstants.MaxOriginalFileNameLength)}  " })
            .IsSuccess.Should().BeTrue();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Create_WithBlankContentType_ShouldReturnContentTypeRequired(string? contentType)
        => AssertFails(AssignmentFile.Create(CreateData() with { ContentType = contentType! }), AssignmentFileError.ContentTypeRequired());

    [Fact]
    public void Create_WithContentTypeAtMaxLength_ShouldSucceed()
        => AssignmentFile.Create(CreateData() with { ContentType = new string('a', AssignmentFileConstants.MaxContentTypeLength) })
            .IsSuccess.Should().BeTrue();

    [Fact]
    public void Create_WithContentTypeOverMaxLength_ShouldReturnContentTypeTooLong()
        => AssertFails(
            AssignmentFile.Create(CreateData() with { ContentType = new string('a', AssignmentFileConstants.MaxContentTypeLength + 1) }),
            AssignmentFileError.ContentTypeTooLong());

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(long.MinValue)]
    public void Create_WithNonPositiveSize_ShouldReturnEmptyFile(long sizeBytes)
        => AssertFails(AssignmentFile.Create(CreateData() with { SizeBytes = sizeBytes }), AssignmentFileError.EmptyFile());

    [Fact]
    public void Create_WithOneByteSize_ShouldSucceed()
        => AssignmentFile.Create(CreateData() with { SizeBytes = 1 }).IsSuccess.Should().BeTrue();

    [Fact]
    public void Create_WithSizeAtMax_ShouldSucceed()
        => AssignmentFile.Create(CreateData() with { SizeBytes = AssignmentFileConstants.MaxSizeBytes }).IsSuccess.Should().BeTrue();

    [Fact]
    public void Create_WithSizeOverMax_ShouldReturnFileTooLarge()
        => AssertFails(
            AssignmentFile.Create(CreateData() with { SizeBytes = AssignmentFileConstants.MaxSizeBytes + 1 }),
            AssignmentFileError.FileTooLarge());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Create_WithBlankUploader_ShouldReturnUploaderRequired(string? uploaderId)
        => AssertFails(AssignmentFile.Create(CreateData() with { UploadedByUserId = uploaderId! }), AssignmentFileError.UploaderRequired());

    [Fact]
    public void Create_WithEverythingInvalid_ShouldReportStorageKeyFirst()
        => AssertFails(AssignmentFile.Create(new AssignmentFileCreateData()), AssignmentFileError.StorageKeyRequired());

    [Fact]
    public void Create_WithBlankFileNameAndContentType_ShouldReportFileNameFirst()
        => AssertFails(
            AssignmentFile.Create(CreateData() with { OriginalFileName = "", ContentType = "" }),
            AssignmentFileError.FileNameRequired());

    [Fact]
    public void Create_WithEmptyFileAndBlankUploader_ShouldReportEmptyFileFirst()
        => AssertFails(
            AssignmentFile.Create(CreateData() with { SizeBytes = 0, UploadedByUserId = "" }),
            AssignmentFileError.EmptyFile());

    private static AssignmentFileCreateData CreateData() => new()
    {
        StorageKey = StorageKey,
        OriginalFileName = FileName,
        ContentType = ContentType,
        SizeBytes = SizeBytes,
        UploadedByUserId = UploaderId
    };

    private static void AssertFails<T>(API.Common.Results.Result<T> result, Error expected)
    {
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().ContainSingle().Which.Should().Be(expected);
    }
}
