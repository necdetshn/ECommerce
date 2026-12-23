using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class CouponUsageConfiguration : IEntityTypeConfiguration<CouponUsageEntity>
{
    public void Configure(EntityTypeBuilder<CouponUsageEntity> builder)
    {
        builder.ConfigureSoftDelete();

        // Relationships
        builder.ConfigureReference(c => c.User, c => c.UserId);
        builder.ConfigureReference(c => c.Coupon, c => c.CouponId);
        builder.ConfigureReference(c => c.Order, c => c.OrderId);

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_CouponUsage_DiscountAmount", "[DiscountAmount] >= 0");

        // Properties
        builder.HasMoneyPrecision(c => c.DiscountAmount);
    }
}
