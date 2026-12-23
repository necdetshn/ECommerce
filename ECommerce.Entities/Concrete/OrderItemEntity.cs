using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class OrderItemEntity : IEntity
{
    public int OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;

    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;
    
    public string ProductName { get; set; } = null!;
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
}