using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Concrete;

public class WalletTransactionEntity : BaseEntity<int>, ICreationAudit
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public int? OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public WalletTransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }
}