using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class OrderItem : IEntity
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public double ProductPrice { get; set; }
    public int Quantity { get; set; }
    public Product? Product { get; set; }
    public Order? Order { get; set; }
}