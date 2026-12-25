using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Models.Coupons;

public class CouponListModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public int? Quantity { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public CouponDiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsReuse { get; set; }
    public bool IsCombinable { get; set; }
}
