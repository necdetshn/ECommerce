using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Favorites;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfFavoriteRepository : EfRepository<FavoriteEntity>, IFavoriteRepository
{
    public EfFavoriteRepository(DataContext context) : base(context) { }

    public Task<FavoriteEntity?> GetIncludingDeletedAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.UserId == userId && x.ProductId == productId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<FavoriteListModel>> GetFavoriteListAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ThenBy(f => f.ProductId)
            .Select(f => new FavoriteListModel
            {
                ProductId = f.ProductId,
                ProductName = f.Product.Name,
                ProductUrl = f.Product.Url,
                CoverImageUrl = f.Product.CoverImage == null
                    ? null
                    : f.Product.CoverImage.WebRoute,
                Price = f.Product.Price,
                Stock = f.Product.Stock,
                IsActive = f.Product.IsActive
            })
            .ToListAsync(cancellationToken);
    }
}
