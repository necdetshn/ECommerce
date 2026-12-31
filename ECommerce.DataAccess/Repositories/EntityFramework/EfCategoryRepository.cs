using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Categories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfCategoryRepository : EfRepository<CategoryEntity>, ICategoryRepository
{
    public EfCategoryRepository(DataContext context) : base(context){}

    public async Task<IReadOnlyList<CategoryListModel>> GetCategoryListAsync(
        Expression<Func<CategoryEntity, bool>>? filter = null,
        Expression<Func<ProductEntity, bool>>? productFilter = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<ProductEntity> products = _context.Products;

        if (productFilter != null)
            products = products.Where(productFilter);

        return await CreateQuery(filter)
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryListModel
            {
                Id = c.Id,
                Name = c.Name,
                ClassName = c.ClassName,
                Url = c.Url,
                ProductCount = products.Count(p => p.CategoryId == c.Id)
            })
            .ToListAsync(cancellationToken);
    }

    public Task<CategoryEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.Id == id,
            cancellationToken);
    }
}
