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

        // Properties
        builder.Property(c => c.Name).HasMaxLength(150);
        builder.Property(c => c.Code).HasMaxLength(50);
        builder.HasDefaultFalse(c => c.IsReuse);
        builder.HasMoneyPrecision(c => c.MinimumOrderAmount);
        builder.HasMoneyPrecision(c => c.DiscountValue);
        builder.HasDefaultTrue(c => c.IsActive);
        builder.HasDefaultFalse(c => c.IsCombinable);

        // Relationships
        builder.ConfigureCollection(c => c.CouponRules, c => c.Coupon, c => c.CouponId);
    }
}