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
        builder.Property(p => p.Name).HasMaxLength(200);
        builder.Property(p => p.Url).HasMaxLength(100);
        builder.HasMoneyPrecision(p => p.Price);

        // Indexes
        builder.HasUniqueIndex(p => p.Url);

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Products_Stock", "[Stock] >= 0");
        builder.ConfigureCheckConstraint("CK_Products_Price", "[Price] >= 0.01");
       
        // Relationships
        builder.ConfigureReference(p => p.Seller, p => p.SellerId);
        builder.ConfigureReference(p => p.CreatedByUser, p => p.CreatedByUserId);
        builder.ConfigureReference(p => p.UpdatedByUser, p => p.UpdatedByUserId);
        builder.ConfigureReference(p => p.DeletedByUser, p => p.DeletedByUserId);
        builder.ConfigureReference(p => p.CoverImage, p => p.CoverImageId);
        builder.ConfigureCollection(p => p.Images, i => i.Product, i => i.ProductId);
    }
}
