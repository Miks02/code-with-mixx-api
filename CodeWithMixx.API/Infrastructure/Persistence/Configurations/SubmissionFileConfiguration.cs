using CodeWithMixx.API.Domain.Entities.SubmissionFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeWithMixx.API.Infrastructure.Persistence.Configurations;

public class SubmissionFileConfiguration : IEntityTypeConfiguration<SubmissionFile>
{
    public void Configure(EntityTypeBuilder<SubmissionFile> builder)
    {
        builder.HasKey(f => f.Id);

        builder.ToTable(t =>
            t.HasCheckConstraint($"CK_SubmissionFiles_{nameof(SubmissionFile.Grade)}_Range", $"\"{nameof(SubmissionFile.Grade)}\" BETWEEN 1 AND 5"));

        builder.Property(f => f.Grade)
            .IsRequired(false);

        builder.Property(f => f.Comment)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(f => f.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(f => f.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.SizeBytes)
            .IsRequired();

        builder.HasOne(f => f.Assignment)
            .WithMany(a => a.SubmissionFiles)
            .HasForeignKey(f => f.AssignmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(f => f.User)
            .WithMany()
            .HasForeignKey(f => f.UploadedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
