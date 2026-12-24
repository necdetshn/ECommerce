using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Entities.Concrete;

[PrimaryKey(nameof(UserId), nameof(RoleId))]
public class UserRoleEntity : IEntity, ICreationAudit, ISoftDelete
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;
    
    public int RoleId { get; set; }
    public RoleEntity Role { get; set; } = null!;

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
}