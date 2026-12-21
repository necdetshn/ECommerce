using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class Order : BaseEntity<int>, ICreationAudit
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public PaymentMethod Method { get; set; } 
    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = [];
    public ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = [];
}