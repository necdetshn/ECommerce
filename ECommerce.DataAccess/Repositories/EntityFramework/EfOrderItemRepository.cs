using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfOrderItemRepository : EfRepository<OrderItemEntity>, IOrderItemRepository
{
    public EfOrderItemRepository(DataContext context) : base(context) { }

    public async Task<IReadOnlyList<OrderItemEntity>> GetByOrderIdAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(i => i.OrderId == orderId && i.Order.UserId == userId)
            .OrderBy(i => i.ProductName)
            .ThenBy(i => i.ProductId)
            .ToListAsync(cancellationToken);
    }
}
