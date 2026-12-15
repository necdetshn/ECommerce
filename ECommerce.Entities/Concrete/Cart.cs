using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class Cart : IEntity, ISoftDelete, IHasCreatedAt
{
    public int UserId { get; set; }
    public User? User { get; set; }
    
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    
    public int Quantity { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}