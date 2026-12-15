using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class UserRole : IEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}