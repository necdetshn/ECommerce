using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class UserEntity : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    [MaxLength(254)]
    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    [Precision(18, 2)]
    public decimal Wallet { get; set; }

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }

    public bool IsEmailConfirmed { get; set; }
    public bool IsWelcomeEmailSent { get; set; }

    public ICollection<RoleEntity> Roles { get; set; } = [];
    public ICollection<UserRoleEntity> UserRoles { get; set; } = [];
    public ICollection<UserTokenEntity> Tokens { get; set; } = [];
}