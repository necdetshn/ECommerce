using ECommerce.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class RoleEntity : BaseEntity<int>, ICreationAudit, ISoftDelete
{
    [Display(Name = "Rol Adı")]
    [Required(ErrorMessage = "{0} boş bırakılamaz")]
    [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$", ErrorMessage = "{0} sadece harf ve rakamlardan oluşabilir. Boşluk ve özel karakter kullanılamaz.")]    
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }

    public ICollection<UserEntity> Users { get; set; } = [];
    public ICollection<UserRoleEntity> UserRoles { get; set; } = [];
}