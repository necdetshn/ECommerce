using ECommerce.Entities.Base;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class User : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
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

    public ICollection<Role> Roles { get; set; } = [];
    public ICollection<UserRole> UserRoles { get; set; } = [];
    public ICollection<UserToken> Tokens { get; set; } = [];
}