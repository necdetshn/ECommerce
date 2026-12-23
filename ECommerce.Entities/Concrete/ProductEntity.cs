using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class ProductEntity : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
{
    public string Name { get; set; } = null!;
    public string Url { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; } 
    public string? Description { get; set; }

    public bool IsActive { get; set; }
    public bool IsOnHomePage { get; set; }
    public bool IsOpportunity { get; set; }

    public Guid? CategoryId { get; set; }
    public CategoryEntity? Category { get; set; }

    public Guid SellerId { get; set; }
    public UserEntity Seller { get; set; } = null!;

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }
    public UserEntity? CreatedByUser { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }
    public UserEntity? UpdatedByUser { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
    public UserEntity? DeletedByUser { get; set; }

    public Guid? CoverImageId { get; set; }
    public FileEntity? CoverImage { get; set; } = null!;

    public ICollection<ProductImageEntity> Images { get; set; } = [];
}