using ECommerce.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models;

public class UserEditModel 
{
    public Guid Id { get; set; }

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
    [DataType(DataType.Password)]
    public string PasswordHash { get; set; } = null!;

    [Display(Name = "Hesap Bakiyesi")]
    [Range(0, 100000000, ErrorMessage = "{0} 0'dan küçük olamaz.")]
    public decimal Wallet { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }

    public bool IsEmailConfirmed { get; set; }
    public bool IsWelcomeEmailSent { get; set; }
}