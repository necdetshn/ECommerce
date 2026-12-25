using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface ICouponUsageRepository : IRepository<CouponUsageEntity>
{
    Task<CouponUsageEntity?> GetIncludingDeletedAsync(
        long id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> GetUsedCouponIdsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}