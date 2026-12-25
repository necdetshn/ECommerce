using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Coupons;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfCouponRepository : EfRepository<CouponEntity>, ICouponRepository
{
    public EfCouponRepository(DataContext context) : base(context) { }

    public Task<CouponEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<CouponListModel>> GetCouponListAsync(
        Expression<Func<CouponEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default)
    {
        return await CreateQuery(filter)
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(x => new CouponListModel
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code,
                Quantity = x.Quantity,
                MinimumOrderAmount = x.MinimumOrderAmount,
                DiscountType = x.DiscountType,
                DiscountValue = x.DiscountValue,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsActive = x.IsActive,
                IsReuse = x.IsReuse,
                IsCombinable = x.IsCombinable
            })
            .ToListAsync(cancellationToken);
    }

    public Task<CouponEntity?> GetByCodeWithRulesAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        return _dbSet
            .AsNoTracking()
            .Include(c => c.CouponRules)
            .FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
    }
}
