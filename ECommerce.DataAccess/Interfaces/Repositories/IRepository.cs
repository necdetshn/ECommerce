using ECommerce.Entities.Base;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IRepository<TEntity> where TEntity : class, IEntity
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? filter = null, 
        CancellationToken cancellationToken = default);
    Task<TEntity?> GetAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default);
    Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default);
    
    void Add(TEntity entity);
    void AddRange(IEnumerable<TEntity> entities);
    void Update(TEntity entity);
    void Delete(TEntity entity);
}