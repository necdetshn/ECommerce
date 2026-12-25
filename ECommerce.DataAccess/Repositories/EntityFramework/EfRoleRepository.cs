using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Roles;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfRoleRepository : EfRepository<RoleEntity>, IRoleRepository
{
    public EfRoleRepository(DataContext context) : base(context) { }

    public Task<RoleEntity?> GetIncludingDeletedAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<RoleListModel>> GetRoleListAsync(
        Expression<Func<RoleEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default)
    {
        return await CreateQuery(filter)
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(x => new RoleListModel
            {
                Id = x.Id,
                Name = x.Name,
                UserCount = x.UserRoles.Count(ur => !ur.User.IsDeleted)
            })
            .ToListAsync(cancellationToken);
    }
}
