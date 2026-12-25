namespace ECommerce.Entities.Models.Carts;

public class CartListModel
{
    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = null!;
    public string ProductUrl { get; set; } = null!;
    public string? CoverImageUrl { get; set; }

    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int Stock { get; set; }

    // public decimal TotalPrice { get { return Price * Quantity; } }
    public decimal TotalPrice => Price * Quantity;
}