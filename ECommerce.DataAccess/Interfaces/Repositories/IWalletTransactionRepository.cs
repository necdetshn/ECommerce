using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Wallets;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IWalletTransactionRepository : IRepository<WalletTransactionEntity>
{
    Task<IReadOnlyList<WalletTransactionListModel>> GetWalletTransactionListAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}