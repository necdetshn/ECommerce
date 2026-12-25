using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IProductHistoryRepository : IRepository<ProductHistoryEntity>
{
    Task<IReadOnlyList<ProductHistoryEntity>> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default);
}