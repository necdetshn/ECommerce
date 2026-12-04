using dotnet_Eticaret.Areas.Admin.Models.Account;

namespace dotnet_Eticaret.Models;

public class Cart
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public User? User { get; set; }
    public Product? Product { get; set; }
}
