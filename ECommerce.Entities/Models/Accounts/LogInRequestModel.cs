using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Accounts;

public class LogInRequestModel
{    
    [Display(Name = "Kullanıcı Adı veya E-Posta")]
    [Required(ErrorMessage = "Lütfen kullanıcı adı veya e-posta adresinizi giriniz.")]
    public string UserNameOrEmail { get; set; } = null!;

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Lütfen şifrenizi giriniz.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Beni Hatırla")]
    public bool RememberMe { get; set; }
}