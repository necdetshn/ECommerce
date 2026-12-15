using ECommerce.Entities.Abstract;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class Coupon : BaseEntity
{    
    public int UserId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public User User { get; set; } = null!;

    [Required(ErrorMessage = "İndirim Adı Zorunludur.")]
    public string? Name { get; set; } = null!;

    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$",
                    ErrorMessage = "Sadece harfler ve rakamlar kullanılabilir.")]
    [Required(ErrorMessage = "İndirim Kodu Zorunludur.")]
    public string Code { get; set; } = null!;
    public int? Quantity { get; set; }
    public bool Reuse { get; set; } = false;
    public int? MinimumOrderAmount { get; set; }

    [Required(ErrorMessage = "İndirim Türü Zorunludur.")]
    public string DiscountType { get; set; } = null!;

    [Required(ErrorMessage = "İndirim Miktarı Zorunludur.")]
    public decimal? DiscountValue { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; } 
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public bool IsCombinable { get; set; } = false;
    public DateTime CreatedAt { get; set; }  = DateTime.Now;
}
