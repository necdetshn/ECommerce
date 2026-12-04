using System.ComponentModel.DataAnnotations;

namespace dotnet_Eticaret.Models.Account;

public class SignUp
{
    public int Id { get; set; }

    [Display(Name = "Kullanıcı Adı")]
    [Required(ErrorMessage = "{0} boş bırakılamaz")]
    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$", ErrorMessage = "{0} sadece harf ve rakamlardan oluşabilir. Boşluk ve özel karakter kullanılamaz.")]    
    public string Name { get; set; } = null!;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "{0} alanı boş bırakılamaz")]
    [EmailAddress(ErrorMessage = "Lütfen geçerli bir {0} giriniz")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "Şifre")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "Şifre Tekrar")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
    public string ConfirmPassword { get; set; } = null!;
}
