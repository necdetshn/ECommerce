using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class ProductHistoryConfiguration : IEntityTypeConfiguration<ProductHistoryEntity>
{
    public void Configure(EntityTypeBuilder<ProductHistoryEntity> builder)
    {
        // Indexes
        builder.HasIndex(h => new { h.ProductId, h.CreatedAt });
    }
}
