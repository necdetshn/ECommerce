using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<CategoryEntity>
{
    public void Configure(EntityTypeBuilder<CategoryEntity> builder)
    {
        // Properties
        builder.Property(c => c.Name).HasMaxLength(100);
        builder.Property(c => c.ClassName).HasMaxLength(100);
        builder.Property(c => c.Url).HasMaxLength(100);

        // Indexes
        builder.HasUniqueIndex(c => c.Name);
        builder.HasUniqueIndex(c => c.Url);

        // Relationships
        builder.ConfigureReference(c => c.Seller, c => c.SellerId);
        builder.ConfigureCollection(c => c.Products, p => p.Category, p => p.CategoryId);
    }
}
