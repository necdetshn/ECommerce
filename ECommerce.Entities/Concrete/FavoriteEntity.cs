using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Entities.Concrete;

[PrimaryKey(nameof(UserId), nameof(ProductId))]
public class FavoriteEntity : IEntity, ICreationAudit, ISoftDelete
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
}