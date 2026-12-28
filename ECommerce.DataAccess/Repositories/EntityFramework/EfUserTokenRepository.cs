using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfUserTokenRepository : EfRepository<UserTokenEntity>, IUserTokenRepository
{
    public EfUserTokenRepository(DataContext context) : base(context) { }

    public Task<UserTokenEntity?> GetByHashAsync(
        string tokenHash,
        UserTokenType tokenType,
        CancellationToken cancellationToken = default)
    {
        return _dbSet
            .SingleOrDefaultAsync(
                t =>t.TokenHash == tokenHash 
                && t.TokenType == tokenType
                && !t.User.IsDeleted, cancellationToken);
    }
}
