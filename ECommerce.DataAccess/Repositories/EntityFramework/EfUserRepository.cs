using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Users;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfUserRepository : EfRepository<UserEntity>, IUserRepository
{
    public EfUserRepository(DataContext context) : base(context){}

    public async Task<IReadOnlyList<UserListModel>> GetUserListAsync(
        Expression<Func<UserEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default)
    {
        return await CreateQuery(filter)
            .AsNoTracking()
            .OrderBy(u => u.Name)
            .Select(u => new UserListModel
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Wallet = u.Wallet,
                IsEmailConfirmed = u.IsEmailConfirmed,
                Roles = u.Roles.Select(r => r.Name).ToList(),
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<UserEntity?> GetWithRolesAsync(
        Expression<Func<UserEntity, bool>> filter, 
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(filter, cancellationToken);
    }

    public Task<UserEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.Id == id,
            cancellationToken);
    }
}
