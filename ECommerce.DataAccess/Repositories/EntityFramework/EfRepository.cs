using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Extensions;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfRepository<TEntity> : IRepository<TEntity> where TEntity : class, IEntity
{
    protected readonly DataContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public EfRepository(DataContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    // Ortak Method
    protected IQueryable<TEntity> CreateQuery(Expression<Func<TEntity, bool>>? filter = null)
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
            query = query.Where(filter);

        return query;
    }

    protected async Task<TEntity?> GetIncludingDeletedAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .IgnoreQueryFilters([SoftDeleteExtensions.FilterName])
            .FirstOrDefaultAsync(filter, cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default)
    {
        return await CreateQuery(filter)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<TEntity?> GetAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        return await CreateQuery(filter)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AnyAsync(filter, cancellationToken);
    }

    public async Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        CancellationToken cancellationToken = default)
    {
        return await CreateQuery(filter)
            .CountAsync(cancellationToken);
    }


    public void Add(TEntity entity)
    {
        _dbSet.Add(entity);
    }
    public void AddRange(IEnumerable<TEntity> entities)
    {
        _dbSet.AddRange(entities);
    }

    public void Update(TEntity entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(TEntity entity)
    {
        _dbSet.Remove(entity);
    }
}