using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class Coupon : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    [Required(ErrorMessage = "İndirim Adı Zorunludur.")]
    public string Name { get; set; } = null!;

    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$",
        ErrorMessage = "Sadece harfler ve rakamlar kullanılabilir.")]
    [Required(
        ErrorMessage = "İndirim Kodu Zorunludur.")]
    public string Code { get; set; } = null!;

    public int? Quantity { get; set; } 
    public bool IsReuse { get; set; }
    public decimal? MinimumOrderAmount { get; set; }

    public CouponDiscountType DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; } 

    public bool IsActive { get; set; } = true;
    public bool IsCombinable { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }

    public ICollection<CouponRule> CouponRules { get; set; } = [];
}