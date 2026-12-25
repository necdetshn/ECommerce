using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IOrderStatusHistoryRepository : IRepository<OrderStatusHistoryEntity>
{
    Task<IReadOnlyList<OrderStatusHistoryEntity>> GetByOrderIdAsync(
        int orderId,
        CancellationToken cancellationToken = default);
}