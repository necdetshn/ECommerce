using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Products;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IProductRepository : IRepository<ProductEntity>
{
    Task<ProductEntity?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProductEntity?> GetByUrlWithDetailsAsync(
        string url,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductListModel>> GetProductListAsync(
        Expression<Func<ProductEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default);

    Task<ProductEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}