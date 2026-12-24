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
        
        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Files_FileSize", "[FileSize] >= 0");
    }
}