using dotnet_Eticaret.Areas.Admin.Models.Account;
using dotnet_Eticaret.Models;

namespace dotnet_Eticaret.Areas.Admin.Models;

public class WalletTransaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int? OrderId { get; set; }
    public Order? Order { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; } = "Hoşgeldin Cüzdan Hediyesi";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
