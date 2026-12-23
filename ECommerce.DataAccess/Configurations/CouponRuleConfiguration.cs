using ECommerce.DataAccess.Extensions;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.Configurations;

public class CouponRuleConfiguration : IEntityTypeConfiguration<CouponRuleEntity>
{
    public void Configure(EntityTypeBuilder<CouponRuleEntity> builder)
    {
        // Primary Key
        builder.HasKey(x => new { x.CouponId, x.Rule });
    }
}
