using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Accounts;

public class PasswordChangeModel
{    
    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "Mevcut Şifre")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = null!;

    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "Yeni Şifre")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = null!;

    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "Yeni Şifre Tekrar")]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
    public string ConfirmPassword { get; set; } = null!;
}