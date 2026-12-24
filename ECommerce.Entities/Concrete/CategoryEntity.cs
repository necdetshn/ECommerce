using ECommerce.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class CategoryEntity : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(100)]
    public string? ClassName { get; set; }

    [MaxLength(100)]
    public string Url { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }
    public UserEntity? CreatedByUser { get; set; } 

    public DateTime? UpdatedAt { get; set; } 
    public Guid? UpdatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }

    public ICollection<ProductEntity> Products { get; set; } = [];
}