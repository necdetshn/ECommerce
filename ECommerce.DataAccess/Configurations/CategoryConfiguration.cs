using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<CategoryEntity>
{
    public void Configure(EntityTypeBuilder<CategoryEntity> builder)
    {
        builder.ConfigureSoftDelete();

        // Indexes
        builder.HasActiveUniqueIndex(c => new
        {
            c.CreatedByUserId,
            c.Name,
        });

        builder.HasActiveUniqueIndex(c => new
        {
            c.CreatedByUserId,
            c.Url,
        });
    }
}
