using ECommerce.Entities.Concrete;
using ECommerce.Entities.Enums;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IUserTokenRepository : IRepository<UserTokenEntity>
{
    void DeleteAsync(object token);
    Task<UserTokenEntity?> GetByHashAsync(
        string tokenHash,
        UserTokenType tokenType,
        CancellationToken cancellationToken = default);
}