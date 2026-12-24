using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class CouponConfiguration : IEntityTypeConfiguration<CouponEntity>
{
    public void Configure(EntityTypeBuilder<CouponEntity> builder)
    {
        builder.ConfigureSoftDelete();
        
        // Properties
        builder.Property(c => c.IsReuse).HasDefaultValue(false);
        builder.Property(c => c.IsActive).HasDefaultValue(true);
        builder.Property(c => c.IsCombinable).HasDefaultValue(false);

        // Indexes
        builder.HasUniqueIndex(c => c.Name);
        builder.HasUniqueIndex(c => c.Code);

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_Coupon_Quantity", "[Quantity] >= 0");
        builder.ConfigureCheckConstraint("CK_Coupon_MinimumOrderAmount", "[MinimumOrderAmount] >= 0.01");
        builder.ConfigureCheckConstraint("CK_Coupon_DiscountValue", "[DiscountValue] >= 0.01");
        builder.ConfigureCheckConstraint("CK_Coupons_DateRange", "[EndDate] >= [StartDate]");
        builder.ConfigureCheckConstraint("CK_Coupons_Percentage", "[DiscountType] <> 1 OR [DiscountValue] <= 100");
        builder.ConfigureCheckConstraint("CK_Coupons_DiscountType", "[DiscountType] IN (1, 2)");
    }
}