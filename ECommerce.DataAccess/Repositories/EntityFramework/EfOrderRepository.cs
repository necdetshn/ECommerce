using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Orders;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfOrderRepository : EfRepository<OrderEntity>, IOrderRepository
{
    public EfOrderRepository(DataContext context) : base(context) { }

    public Task<OrderEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<OrderListModel>> GetOrderListAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .Select(x => new OrderListModel
            {
                Id = x.Id,
                UserId = x.UserId,
                SubTotal = x.SubTotal,
                DiscountAmount = x.DiscountAmount,
                ShippingAmount = x.ShippingAmount,
                TotalAmount = x.TotalAmount,
                Method = x.Method,
                Status = x.Status,
                ItemCount = x.OrderItems.Sum(i => i.Quantity),
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public Task<OrderEntity?> GetByIdWithDetailsAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return _dbSet
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Include(o => o.OrderStatusHistories.OrderBy(h => h.CreatedAt).ThenBy(h => h.Id))
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId, cancellationToken);
    }
}
