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
        CancellationToken cancellationToken = default)
    {
        return await CreateQuery(filter)
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryListModel
            {
                Id = c.Id,
                Name = c.Name,
                ClassName = c.ClassName,
                Url = c.Url,
                ProductCount = c.Products.Count,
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
