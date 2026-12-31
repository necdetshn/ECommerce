using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Products;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfProductRepository : EfRepository<ProductEntity>, IProductRepository
{
    public EfProductRepository(DataContext context) : base(context) { }

    private IQueryable<ProductEntity> WithDetails()
    {
        return _dbSet
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .Include(p => p.CoverImage)
            .Include(p => p.Images)
                .ThenInclude(i => i.File);
    }

    public async Task<ProductEntity?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await WithDetails().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
    public async Task<ProductEntity?> GetByUrlWithDetailsAsync(
        string url, 
        CancellationToken cancellationToken = default)
    {
        return await WithDetails().FirstOrDefaultAsync(p => p.Url == url, cancellationToken);
    }

    public async Task<IReadOnlyList<ProductListModel>> GetProductListAsync(
        Expression<Func<ProductEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default)
    {

        return await CreateQuery(filter)
            .AsNoTracking()
            .Select(p => new ProductListModel
            {
                Id = p.Id,
                Name = p.Name,
                Url = p.Url,
                Price = p.Price,
                Stock = p.Stock,
                CategoryName = p.Category == null ? null : p.Category.Name,
                SellerName = p.Seller.Name,
                CoverImageUrl = p.CoverImage == null ? null : p.CoverImage.WebRoute,
                ChangedAt = p.UpdatedAt ?? p.CreatedAt,
            })
            .OrderByDescending(p => p.ChangedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<ProductEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.Id == id,
            cancellationToken);
    }
}
