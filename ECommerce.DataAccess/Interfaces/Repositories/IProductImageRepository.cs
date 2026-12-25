using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IProductImageRepository : IRepository<ProductImageEntity>
{
    Task<IReadOnlyList<ProductImageEntity>> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default);
}