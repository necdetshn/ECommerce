
namespace ECommerce.Entities.Models.Favorites;

public class SessionFavorite
{
    public int ProductId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Product? Product { get; set; }
}