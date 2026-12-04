using System.ComponentModel.DataAnnotations;

namespace dotnet_Eticaret.Areas.Admin.Models.Account;

public class User
{
    public int Id { get; set; }

    [Display(Name = "Kullanıcı Adı")]
    [Required(ErrorMessage = "{0} boş bırakılamaz")]
    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$",
        ErrorMessage = "{0} sadece harf ve rakamlardan oluşabilir. Boşluk ve özel karakter kullanılamaz.")]
    public string Name { get; set; } = null!;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "{0} alanı boş bırakılamaz")]
    [EmailAddress(ErrorMessage = "Lütfen geçerli bir {0} giriniz")]
    public string Email { get; set; } = null!;

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [StringLength(64, MinimumLength = 6, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    public bool IsEmailConfirmed { get; set; } = false;
    public string? EmailConfirmationToken { get; set; }
    public DateTime? EmailConfirmationTokenExpiresAt { get; set; }

    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiresAt { get; set; }

    public bool HasReceivedWelcomeEmail { get; set; } = false;

    [Display(Name = "Hesap Bakiyesi")]
    [Range(0, 100000000, ErrorMessage = "{0} 0'dan küçük olamaz.")]
    public decimal Wallet { get; set; } = 50000;
    public UserRole? UserRole { get; set; }

    public bool IsDeleted { get; set; } = false;
}

// public class Customer : User
// {
//     // sepet bilgisi
// }   
// public class Seller : User
// {
//     // haftalık satış adedi
// }   