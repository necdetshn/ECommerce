using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Carts;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface ICartRepository : IRepository<CartEntity>
{
    Task<CartEntity?> GetIncludingDeletedAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CartListModel>> GetCartListAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task ClearCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

}