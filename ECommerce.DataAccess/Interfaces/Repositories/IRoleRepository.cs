using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Roles;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IRoleRepository : IRepository<RoleEntity>
{
    Task<RoleEntity?> GetIncludingDeletedAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoleListModel>> GetRoleListAsync(
        Expression<Func<RoleEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default);
}