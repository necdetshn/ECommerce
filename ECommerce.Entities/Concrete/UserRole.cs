using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class UserRole : IEntity, ICreationAudit, ISoftDelete
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
}