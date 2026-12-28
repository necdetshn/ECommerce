using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IOrderItemRepository : IRepository<OrderItemEntity>
{
    Task<IReadOnlyList<OrderItemEntity>> GetByOrderIdAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default);
}