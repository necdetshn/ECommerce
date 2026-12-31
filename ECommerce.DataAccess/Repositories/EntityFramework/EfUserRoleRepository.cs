using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfUserRoleRepository : EfRepository<UserRoleEntity>, IUserRoleRepository
{
    public EfUserRoleRepository(DataContext context) : base(context) { }

    public Task<UserRoleEntity?> GetIncludingDeletedAsync(
        Guid userId,
        int roleId,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.UserId == userId 
            && x.RoleId == roleId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetRoleNamesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ur => ur.UserId == userId && !ur.User.IsDeleted && !ur.Role.IsDeleted)
            .OrderBy(ur => ur.Role.Name)
            .Select(ur => ur.Role.Name)
            .ToListAsync(cancellationToken);
    }
}
