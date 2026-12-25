namespace ECommerce.Entities.Models.Favorites;

public class FavoriteListModel
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string ProductUrl { get; set; } = null!;
    public string? CoverImageUrl { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; }
}
