using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfCouponRuleRepository : EfRepository<CouponRuleEntity>, ICouponRuleRepository
{
    public EfCouponRuleRepository(DataContext context) : base(context) { }

    public async Task<IReadOnlyList<CouponRuleEntity>> GetByCouponIdsAsync(
        IReadOnlyCollection<Guid> couponIds,
        CancellationToken cancellationToken = default)
    {
        if (couponIds.Count == 0) return [];

        return await _dbSet
            .AsNoTracking()
            .Where(r => couponIds.Contains(r.CouponId))
            .ToListAsync(cancellationToken);
    }
}
