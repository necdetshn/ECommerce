using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface ICouponHistoryRepository : IRepository<CouponHistoryEntity>
{
    Task<IReadOnlyList<CouponHistoryEntity>> GetByCouponIdAsync(
        Guid couponId,
        CancellationToken cancellationToken = default);
}