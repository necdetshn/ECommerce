using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class CouponEntity : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    [Required(ErrorMessage = "İndirim Adı Zorunludur.")]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$",
        ErrorMessage = "Sadece harfler ve rakamlar kullanılabilir.")]
    [Required(
        ErrorMessage = "İndirim Kodu Zorunludur.")]
    [MaxLength(50)]
    public string Code { get; set; } = null!;

    public int? Quantity { get; set; } 

    public bool IsReuse { get; set; }

    [Precision(18, 2)]
    public decimal? MinimumOrderAmount { get; set; }

    public CouponDiscountType DiscountType { get; set; }

    [Precision(18, 2)]
    public decimal DiscountValue { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; } 

    public bool IsActive { get; set; } = true;
    public bool IsCombinable { get; set; }

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }

    public ICollection<CouponRuleEntity> CouponRules { get; set; } = [];
}