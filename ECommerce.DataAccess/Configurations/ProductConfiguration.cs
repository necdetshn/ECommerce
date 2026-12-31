using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        builder.ConfigureSoftDelete();

        // Properties
        builder.Property(p => p.IsActive).HasDefaultValue(false);
        builder.Property(p => p.IsOnHomePage).HasDefaultValue(false);
        builder.Property(p => p.IsOpportunity).HasDefaultValue(false);

        // Indexes
        builder.HasActiveUniqueIndex(p => new
        {
            p.SellerId,
            p.Url
        });

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Products_Stock", "[Stock] >= 0");
        builder.ConfigureCheckConstraint("CK_Products_Price", "[Price] >= 0.01");
    }
}
