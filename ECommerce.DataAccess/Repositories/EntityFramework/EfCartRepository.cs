using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Carts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfCartRepository : EfRepository<CartEntity>, ICartRepository
{
    public EfCartRepository(DataContext context) : base(context){}

    public async Task<IReadOnlyList<CartListModel>> GetCartListAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CartListModel
            {
                ProductId = c.ProductId,
                ProductName = c.Product.Name,
                ProductUrl = c.Product.Url,
                CoverImageUrl = c.Product.CoverImage == null
                    ? null
                    : c.Product.CoverImage.WebRoute,
                Price = c.Product.Price,
                Quantity = c.Quantity,
                Stock = c.Product.Stock
            })
            .ToListAsync(cancellationToken);
    }
    public async Task<CartEntity?> GetIncludingDeletedAsync(
        Guid userId, 
        Guid productId, 
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId, cancellationToken);
    }

    public async Task ClearCartAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
    {
        var cartItems = await _dbSet
            .Where(c => c.UserId == userId)
            .ToListAsync(cancellationToken);

        _dbSet.RemoveRange(cartItems);
    }
}