using ECommerce.Entities.Base;
using ECommerce.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Entities.Concrete;

public class WalletTransactionEntity : BaseEntity<long>, ICreationAudit
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public Guid? OrderId { get; set; }
    public OrderEntity? Order { get; set; }

    public WalletTransactionType TransactionType { get; set; }

    [Precision(18, 2)]
    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }
}