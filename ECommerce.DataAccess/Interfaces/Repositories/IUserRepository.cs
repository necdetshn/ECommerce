using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Users;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IUserRepository : IRepository<UserEntity>
{
    Task<IReadOnlyList<UserListModel>> GetUserListAsync(
        Expression<Func<UserEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default);

    Task<UserEntity?> GetWithRolesAsync(
        Expression<Func<UserEntity, bool>> filter,
        CancellationToken cancellationToken = default);

    Task<UserEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}