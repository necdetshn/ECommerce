using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Entities.Concrete;

[PrimaryKey(nameof(CouponId), nameof(Rule))]
public class CouponRuleEntity : IEntity
{
    public Guid CouponId { get; set; }
    public CouponEntity Coupon { get; set; } = null!;

    public CouponRuleType Rule { get; set; }

    public List<Guid> TargetIds { get; set; } = [];
}