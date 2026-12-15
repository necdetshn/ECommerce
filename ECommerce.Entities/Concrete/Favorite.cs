using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class Favorite : IEntity
{
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public User? User { get; set; }
    public Product? Product { get; set; }
}