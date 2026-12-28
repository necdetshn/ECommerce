using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IOrderStatusHistoryRepository : IRepository<OrderStatusHistoryEntity>
{
    Task<IReadOnlyList<OrderStatusHistoryEntity>> GetByOrderIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);
}