using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class CategoryHistoryEntity : BaseEntity<long>, ICreationAudit
{
    public Guid CategoryId { get; set; }
    public CategoryEntity Category { get; set; } = null!;

    public string OldValues { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public UserEntity? CreatedByUser { get; set; }
}