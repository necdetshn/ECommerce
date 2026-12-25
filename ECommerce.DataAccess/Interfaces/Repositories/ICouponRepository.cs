using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Coupons;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface ICouponRepository : IRepository<CouponEntity>
{
    Task<CouponEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CouponListModel>> GetCouponListAsync(
        Expression<Func<CouponEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default);

    Task<CouponEntity?> GetByCodeWithRulesAsync(
        string code,
        CancellationToken cancellationToken = default);
}