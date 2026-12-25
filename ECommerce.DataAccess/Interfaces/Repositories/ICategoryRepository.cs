using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Categories;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface ICategoryRepository : IRepository<CategoryEntity>
{
    Task<IReadOnlyList<CategoryListModel>> GetCategoryListAsync(
        Expression<Func<CategoryEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default);

    Task<CategoryEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}