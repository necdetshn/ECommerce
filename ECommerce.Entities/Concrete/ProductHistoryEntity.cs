using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class ProductHistoryEntity : BaseEntity<long>, ICreationAudit
{
    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public string OldValues { get; set; } = null!;
    public string NewValues { get; set; } = null!;

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }
    public UserEntity? CreatedByUser { get; set; }
}