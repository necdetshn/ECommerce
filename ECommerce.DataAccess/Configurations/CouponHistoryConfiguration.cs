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
    }
}
