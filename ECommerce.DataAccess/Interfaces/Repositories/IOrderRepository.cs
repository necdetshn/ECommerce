using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Orders;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IOrderRepository : IRepository<OrderEntity>
{
    Task<OrderEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderListModel>> GetOrderListAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<OrderEntity?> GetByIdWithDetailsAsync(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken = default);
}