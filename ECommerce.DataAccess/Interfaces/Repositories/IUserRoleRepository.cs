using ECommerce.Entities.Concrete;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IUserRoleRepository : IRepository<UserRoleEntity>
{
    Task<UserRoleEntity?> GetIncludingDeletedAsync(
        Guid userId,
        int roleId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRoleNamesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}