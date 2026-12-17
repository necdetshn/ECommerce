using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class WalletTransaction : BaseEntity<int>, ICreationAudit
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    public WalletTransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }
}