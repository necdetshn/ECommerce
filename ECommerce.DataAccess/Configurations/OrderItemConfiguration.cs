using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItemEntity>
{
    public void Configure(EntityTypeBuilder<OrderItemEntity> builder)
    {
        // Primary Key
        builder.HasKey(x => new { x.OrderId, x.ProductId });

        // Relationships
        builder.ConfigureReference(o => o.Product, o => o.ProductId);

        // Properties
        builder.Property(o => o.ProductName).HasMaxLength(200);
        builder.HasMoneyPrecision(o => o.ProductPrice);

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_OrderItem_ProductPrice", "[ProductPrice] >= 0");
        builder.ConfigureCheckConstraint("CK_OrderItem_Quantity", "[Quantity] >= 1");
    }
}
