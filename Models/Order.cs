using dotnet_Eticaret.Areas.Admin.Models.Account;

namespace dotnet_Eticaret.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int PaymentMethodId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int OrderStatuId { get; set; }
    public OrderStatu OrderStatu { get; set; } = null!;
    public int? IyzicoPaymentId { get; set; }
}
