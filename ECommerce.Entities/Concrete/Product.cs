using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class Product : BaseEntity<Guid>, ICreationAudit, IUpdateAudit, ISoftDelete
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
    public Category? Category { get; set; }

    public Guid SellerId { get; set; }
    public User Seller { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }
    public User? UpdatedByUser { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
    public User? DeletedByUser { get; set; }

    public Guid? CoverImageId { get; set; }
    public File? CoverImage { get; set; } = null!;

    public ICollection<ProductImage> Images { get; set; } = [];
}