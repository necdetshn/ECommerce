using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Wallets;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfWalletTransactionRepository : EfRepository<WalletTransactionEntity>, IWalletTransactionRepository
{
    public EfWalletTransactionRepository(DataContext context) : base(context) { }

    public async Task<IReadOnlyList<WalletTransactionListModel>> GetWalletTransactionListAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .ThenByDescending(w => w.Id)
            .Select(x => new WalletTransactionListModel
            {
                Id = x.Id,
                OrderId = x.OrderId,
                TransactionType = x.TransactionType,
                Amount = x.Amount,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}
