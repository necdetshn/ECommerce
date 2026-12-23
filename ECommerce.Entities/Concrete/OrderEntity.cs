using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class OrderEntity : BaseEntity<int>, ICreationAudit, ISoftDelete
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingAmount { get; set; }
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