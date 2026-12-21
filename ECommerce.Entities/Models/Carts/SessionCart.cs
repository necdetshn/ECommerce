
using ECommerce.Entities.Concrete;

namespace ECommerce.Entities.Models.Carts;

public class SessionCart
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}