using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        // Relationships
        builder.ConfigureReference(o => o.User, o => o.UserId);
        builder.ConfigureCollection(
            o => o.OrderItems,
            oi => oi.Order,
            oi => oi.OrderId);
        builder.ConfigureCollection(
            o => o.OrderStatusHistories,
            osh => osh.Order,
            osh => osh.OrderId);

        // Properties
        builder.HasMoneyPrecision(o => o.SubTotal);
        builder.HasMoneyPrecision(o => o.DiscountAmount);
        builder.HasMoneyPrecision(o => o.ShippingAmount);
        builder.HasMoneyPrecision(o => o.TotalAmount);

        // Indexes
        builder.HasIndex(o => new { o.UserId, o.CreatedAt });

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Order_SubTotal", "[SubTotal] >= 0");
        builder.ConfigureCheckConstraint("CK_Order_DiscountAmount", "[DiscountAmount] >= 0");
        builder.ConfigureCheckConstraint("CK_Order_ShippingAmount", "[ShippingAmount] >= 0");
        builder.ConfigureCheckConstraint("CK_Order_TotalAmount", "[TotalAmount] >= 0");
    }
}
