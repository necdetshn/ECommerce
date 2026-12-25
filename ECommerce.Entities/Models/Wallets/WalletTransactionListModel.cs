using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Models.Wallets;

public class WalletTransactionListModel
{
    public long Id { get; set; }
    public int? OrderId { get; set; }
    public WalletTransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}
