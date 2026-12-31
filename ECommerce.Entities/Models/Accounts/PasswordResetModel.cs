using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Accounts;

public class PasswordResetModel
{
    [Required]
    public string Token { get; set; } = null!;

    [Display(Name = "Yeni Şifre")]
    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Yeni Şifre Tekrar")]
    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
    public string ConfirmPassword { get; set; } = null!;
}