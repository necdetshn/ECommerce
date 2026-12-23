using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class CouponRuleEntity : IEntity
{
    public Guid CouponId { get; set; }
    public CouponEntity Coupon { get; set; } = null!;

    public CouponRuleType Rule { get; set; }

    public List<Guid> TargetIds { get; set; } = [];
}