using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class SavedCardConfiguration : IEntityTypeConfiguration<SavedCardEntity>
{
    public void Configure(EntityTypeBuilder<SavedCardEntity> builder)
    {
        // Properties
        builder.Property(c => c.Use3DSecure).HasDefaultValue(false);
    }
}
