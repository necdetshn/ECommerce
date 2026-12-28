using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Entities.Concrete;

public class CouponUsageEntity : BaseEntity<long>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public Guid CouponId { get; set; }
    public CouponEntity Coupon { get; set; } = null!;

    public Guid OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;

    [Precision(18, 2)]
    public decimal DiscountAmount { get; set; }

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
}