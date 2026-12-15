using ECommerce.Entities.Abstract;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class User : BaseEntity, IHasCreatedAt, ISoftDelete
{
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

    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}