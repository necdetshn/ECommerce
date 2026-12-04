using System.ComponentModel.DataAnnotations;
using dotnet_Eticaret.Areas.Admin.Models.Account;

namespace dotnet_Eticaret.Areas.Admin.Models.Coupon;

public class Coupon
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "İnidirim Adı Zorunludur.")]
    public string? Name { get; set; } = null!;

    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$",
                    ErrorMessage = "Sadece harfler ve rakamlar kullanılabilir.")]
    [Required(ErrorMessage = "İnidirim Kodu Zorunludur.")]
    public string Code { get; set; } = null!;
    public int? Quantity { get; set; }
    public bool Reuse { get; set; } = false;
    public int? MinimumOrderAmount { get; set; } = 0;

    [Required(ErrorMessage = "İndirim Türü Zorunludur.")]
    public string DiscountType { get; set; } = null!;

    [Required(ErrorMessage = "İndirim Miktarı Zorunludur.")]
    public int? DiscountValue { get; set; } 

    public DateTime StartDate { get; set; } = DateTime.Now;
    public DateTime? EndDate { get; set; } 
    public DateTime CreatedAt { get; set; }  = DateTime.Now;
    public int UserId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public User? User { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public bool IsCombinable { get; set; } = false;
}
