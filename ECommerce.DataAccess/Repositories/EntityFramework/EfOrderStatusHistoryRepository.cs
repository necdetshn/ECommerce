using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfOrderStatusHistoryRepository : EfRepository<OrderStatusHistoryEntity>, IOrderStatusHistoryRepository
{
    public EfOrderStatusHistoryRepository(DataContext context) : base(context) { }

    public async Task<IReadOnlyList<OrderStatusHistoryEntity>> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(h => h.OrderId == orderId)
            .OrderByDescending(h => h.CreatedAt)
            .ThenByDescending(h => h.Id)
            .ToListAsync(cancellationToken);
    }
}
