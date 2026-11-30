using CodeWithMixx.API.Domain.Entities.Admins;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeWithMixx.API.Infrastructure.Persistence.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.HasKey(x => x.UserId);
        
        builder.HasOne(x => x.User)
            .WithOne(x => x.Admin)
            .HasForeignKey<Admin>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Navigation(x => x.Inquiries)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(x => x.Reservations)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(x => x.Assignments)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}