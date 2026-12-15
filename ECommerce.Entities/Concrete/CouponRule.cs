using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class CouponRule : IEntity
{
    public int CouponId { get; set; }
    public Coupon? Coupon { get; set; }

    public int CouponTypeId { get; set; }
    public CouponType? CouponType { get; set; }

    public int TargetId { get; set; }
}