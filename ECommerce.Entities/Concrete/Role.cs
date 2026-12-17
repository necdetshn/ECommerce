using ECommerce.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class Role : BaseEntity<int>, ICreationAudit
{
    [Display(Name = "Rol Adı")]
    [Required(ErrorMessage = "{0} boş bırakılamaz")]
    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$", ErrorMessage = "{0} sadece harf ve rakamlardan oluşabilir. Boşluk ve özel karakter kullanılamaz.")]    
    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }

    public ICollection<User> Users { get; set; } = [];
    public ICollection<UserRole> UserRoles { get; set; } = [];
}