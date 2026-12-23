using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class FileConfiguration : IEntityTypeConfiguration<FileEntity>
{
    public void Configure(EntityTypeBuilder<FileEntity> builder)
    {
        builder.ConfigureSoftDelete();
        
        // Relationships
        builder.ConfigureReference(f => f.User, f => f.UserId);

        // Properties
        builder.Property(f => f.OriginalName).HasMaxLength(255);
        builder.Property(f => f.FileName).HasMaxLength(255);
        builder.Property(f => f.Extension).HasMaxLength(20);
        builder.Property(f => f.ContentType).HasMaxLength(150);
        

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Files_FileSize", "[FileSize] >= 0");
    }
}