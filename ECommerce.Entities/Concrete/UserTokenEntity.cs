using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class UserTokenEntity : BaseEntity<long>, ICreationAudit
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public UserTokenType TokenType { get; set; }
    public string TokenHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public DateTime? RevokedAt { get; set; }

    public string? CreatedIpAddress { get; set; }
    public string? CreatedUserAgent { get; set; }

    public string? UsedIpAddress { get; set; }
    public string? UsedUserAgent { get; set; }
}