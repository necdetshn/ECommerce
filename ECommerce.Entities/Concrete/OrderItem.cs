using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class OrderItem : IEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public string ProductName { get; set; } = null!;
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
}