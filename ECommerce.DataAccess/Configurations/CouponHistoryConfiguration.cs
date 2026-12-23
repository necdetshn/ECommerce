using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class CouponHistoryConfiguration : IEntityTypeConfiguration<CouponHistoryEntity>
{
    public void Configure(EntityTypeBuilder<CouponHistoryEntity> builder)
    {
        // Indexes
        builder.HasIndex(h => new { h.CouponId, h.CreatedAt });

        // Relationships
        builder.ConfigureReference(h => h.Coupon, h => h.CouponId);
        builder.ConfigureReference(h => h.CreatedByUser, h => h.CreatedByUserId);
    }
}
