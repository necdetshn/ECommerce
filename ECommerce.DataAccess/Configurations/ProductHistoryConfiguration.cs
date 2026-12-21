using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class ProductHistoryConfiguration : IEntityTypeConfiguration<ProductHistory>
{
    public void Configure(EntityTypeBuilder<ProductHistory> builder)
    {
        // Indexes
        builder.HasIndex(h => new { h.ProductId, h.CreatedAt });

        // Relationships
        builder.ConfigureReference(h => h.Product, h => h.ProductId);
        builder.ConfigureReference(h => h.CreatedByUser, h => h.CreatedByUserId);
    }
}
