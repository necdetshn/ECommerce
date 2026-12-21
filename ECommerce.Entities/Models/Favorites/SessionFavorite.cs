
using ECommerce.Entities.Concrete;

namespace ECommerce.Entities.Models.Favorites;

public class SessionFavorite
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}