using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class User : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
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