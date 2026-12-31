using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfProductImageRepository : EfRepository<ProductImageEntity>, IProductImageRepository
{
    public EfProductImageRepository(DataContext context) : base(context) { }

    public async Task<IReadOnlyList<ProductImageEntity>> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(i => i.File)
            .Where(i => i.ProductId == productId && !i.Product.IsDeleted)
            .OrderByDescending(i => i.FileId == i.Product.CoverImageId)
            .ThenBy(i => i.DisplayOrder)
            .ToListAsync(cancellationToken);
    }
}
