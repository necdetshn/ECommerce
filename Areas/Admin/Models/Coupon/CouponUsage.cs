using dotnet_Eticaret.Areas.Admin.Models.Account;
using dotnet_Eticaret.Models;

namespace dotnet_Eticaret.Areas.Admin.Models.Coupon;

public class CouponUsage
{
    public int Id { get; set; }

    public int CouponId { get; set; }
    public Coupon? Coupon { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int? OrderId { get; set; }
    public Order? Order { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public decimal DiscountAmount { get; set; }
}