using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Entities.Concrete;

public class OrderEntity : BaseEntity<Guid>, ICreationAudit, ISoftDelete
{
    public int OrderNo { get; set; }
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    [Precision(18, 2)]
    public decimal SubTotal { get; set; }

    [Precision(18, 2)]
    public decimal DiscountAmount { get; set; }

    [Precision(18, 2)]
    public decimal ShippingAmount { get; set; }

    [Precision(18, 2)]
    public decimal TotalAmount { get; set; }

    public PaymentMethod Method { get; set; }
    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }

    public ICollection<OrderItemEntity> OrderItems { get; set; } = [];
    public ICollection<OrderStatusHistoryEntity> OrderStatusHistories { get; set; } = [];
}