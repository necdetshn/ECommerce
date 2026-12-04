namespace dotnet_Eticaret.Areas.Admin.Models.Coupon;

public class CouponRule
{
    public int CouponId { get; set; }
    public Coupon? Coupon { get; set; }

    public int CouponTypeId { get; set; }
    public CouponType? CouponType { get; set; }

    public int TargetId { get; set; }
}
