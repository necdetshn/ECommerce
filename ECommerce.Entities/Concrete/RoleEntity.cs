using ECommerce.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class RoleEntity : BaseEntity<int>, ICreationAudit, ISoftDelete
{  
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