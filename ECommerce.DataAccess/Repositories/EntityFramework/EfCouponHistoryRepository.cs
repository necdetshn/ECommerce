using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfCouponHistoryRepository : EfRepository<CouponHistoryEntity>, ICouponHistoryRepository
{
    public EfCouponHistoryRepository(DataContext context) : base(context) { }

    public async Task<IReadOnlyList<CouponHistoryEntity>> GetByCouponIdAsync(
        Guid couponId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(h => h.CouponId == couponId)
            .OrderByDescending(h => h.CreatedAt)
            .ThenByDescending(h => h.Id)
            .ToListAsync(cancellationToken);
    }
}
