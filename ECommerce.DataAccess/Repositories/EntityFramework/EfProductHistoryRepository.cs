using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfProductHistoryRepository : EfRepository<ProductHistoryEntity>, IProductHistoryRepository
{
    public EfProductHistoryRepository(DataContext context) : base(context) { }

    public async Task<IReadOnlyList<ProductHistoryEntity>> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(h => h.ProductId == productId)
            .OrderByDescending(h => h.CreatedAt)
            .ThenByDescending(h => h.Id)
            .ToListAsync(cancellationToken);
    }
}
