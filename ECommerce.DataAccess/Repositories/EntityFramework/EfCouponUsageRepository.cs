using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfCouponUsageRepository : EfRepository<CouponUsageEntity>, ICouponUsageRepository
{
    public EfCouponUsageRepository(DataContext context) : base(context) { }

    public Task<CouponUsageEntity?> GetIncludingDeletedAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetUsedCouponIdsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.UserId == userId)
            .Select(c => c.CouponId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
