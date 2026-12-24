using ECommerce.Entities.Concrete;

namespace ECommerce.Entities.Models.Products;

public class ProductListModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;
    public string Url { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? CategoryName { get; set; }
    public string SellerName { get; set; } = null!;
    public string? CoverImageUrl { get; set; }

    public DateTime CreatedAt { get; set; }
}