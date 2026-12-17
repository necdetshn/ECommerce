using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class OrderStatusHistory : BaseEntity<long>, ICreationAudit
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }
}