using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class OrderStatuHistory : IEntity
{
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int OrderStatuId { get; set; }
    public OrderStatus? OrderStatu { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}