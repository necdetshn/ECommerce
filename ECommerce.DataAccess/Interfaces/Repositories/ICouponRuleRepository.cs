using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface ICouponRuleRepository : IRepository<CouponRuleEntity>
{
    Task<IReadOnlyList<CouponRuleEntity>> GetByCouponIdsAsync(
        IReadOnlyCollection<Guid> couponIds,
        CancellationToken cancellationToken = default);
}