using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class OrderStatusHistoryEntity : BaseEntity<long>, ICreationAudit
{
    public Guid OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;

    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }
}