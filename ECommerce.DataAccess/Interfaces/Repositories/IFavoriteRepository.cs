using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Favorites;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IFavoriteRepository : IRepository<FavoriteEntity>
{
    Task<FavoriteEntity?> GetIncludingDeletedAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FavoriteListModel>> GetFavoriteListAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
