using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder.ConfigureSoftDelete();

        // Indexes
        builder.HasIndex(o => new { o.UserId, o.CreatedAt });

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Order_SubTotal", "[SubTotal] >= 0");
        builder.ConfigureCheckConstraint("CK_Order_DiscountAmount", "[DiscountAmount] >= 0");
        builder.ConfigureCheckConstraint("CK_Order_ShippingAmount", "[ShippingAmount] >= 0");
        builder.ConfigureCheckConstraint("CK_Order_TotalAmount", "[TotalAmount] >= 0");
    }
}
