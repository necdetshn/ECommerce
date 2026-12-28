using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Accounts;

public class AccountSettingsModel
{
    [Display(Name = "Kullanıcı Adı")]
    [Required(ErrorMessage = "{0} boş bırakılamaz")]
    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$", ErrorMessage = "{0} sadece harf ve rakamlardan oluşabilir. Boşluk ve özel karakter kullanılamaz.")]    
    public string Name { get; set; } = null!;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "{0} alanı boş bırakılamaz")]
    [EmailAddress(ErrorMessage = "Lütfen geçerli bir {0} giriniz")]
    public string Email { get; set; } = null!;
}