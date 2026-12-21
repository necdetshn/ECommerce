using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class ProductHistory : BaseEntity<long>, ICreationAudit
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string OldValues { get; set; } = null!;
    public string NewValues { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
}