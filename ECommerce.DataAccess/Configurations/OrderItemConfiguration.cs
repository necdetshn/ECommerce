using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItemEntity>
{
    public void Configure(EntityTypeBuilder<OrderItemEntity> builder)
    {
        // Check Constraints
        builder.ConfigureCheckConstraint("CK_OrderItem_ProductPrice", "[ProductPrice] >= 0");
        builder.ConfigureCheckConstraint("CK_OrderItem_Quantity", "[Quantity] >= 1");
    }
}
