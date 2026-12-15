using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class CouponUsage : IEntity
{
    public int CouponId { get; set; }
    public Coupon? Coupon { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int? OrderId { get; set; }
    public Order? Order { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public decimal DiscountAmount { get; set; }
}