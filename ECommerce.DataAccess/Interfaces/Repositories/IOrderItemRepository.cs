using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IOrderItemRepository : IRepository<OrderItemEntity>
{
    Task<IReadOnlyList<OrderItemEntity>> GetByOrderIdAsync(
        int orderId,
        Guid userId,
        CancellationToken cancellationToken = default);
}