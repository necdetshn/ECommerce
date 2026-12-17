using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class Category : BaseEntity<Guid>, ICreationAudit, IUpdateAudit
{
    public Guid? SellerId { get; set; }
    public User? Seller { get; set; } 

    public string Name { get; set; } = null!;
    public string? ClassName { get; set; }
    public string Url { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }

    public DateTime? UpdatedAt { get; set; } 
    public Guid? UpdatedByUserId { get; set; }

    public ICollection<Product> Products { get; set; } = [];
}