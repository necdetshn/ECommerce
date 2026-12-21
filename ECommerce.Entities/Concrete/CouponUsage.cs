using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class CouponUsage : BaseEntity<long>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid CouponId { get; set; }
    public Coupon Coupon { get; set; } = null!;

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public decimal DiscountAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
}