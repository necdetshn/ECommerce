
namespace ECommerce.Entities.Models.Carts;

public class SessionCart
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Product? Product { get; set; }
}