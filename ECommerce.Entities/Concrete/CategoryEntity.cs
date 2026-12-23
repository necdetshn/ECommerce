using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class CategoryEntity : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    public string Name { get; set; } = null!;
    public string? ClassName { get; set; }
    public string Url { get; set; } = null!;
    
    public Guid? SellerId { get; set; }
    public UserEntity? Seller { get; set; }

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; } 
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }

    public ICollection<ProductEntity> Products { get; set; } = [];
}