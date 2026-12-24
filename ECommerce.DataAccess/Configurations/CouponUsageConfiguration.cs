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

        // Check Constraints
        builder.ConfigureCheckConstraint("CK_CouponUsage_DiscountAmount", "[DiscountAmount] >= 0");
    }
}
