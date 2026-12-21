using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class CouponRule : IEntity
{
    public Guid CouponId { get; set; }
    public Coupon Coupon { get; set; } = null!;

    public CouponRuleType Rule { get; set; }

    public List<Guid> TargetIds { get; set; } = [];
}