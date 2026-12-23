using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class CouponHistoryEntity : BaseEntity<long>, ICreationAudit
{
    public Guid CouponId { get; set; }
    public CouponEntity Coupon { get; set; } = null!;

    public string OldValues { get; set; } = null!;

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }
    public UserEntity? CreatedByUser { get; set; }
}