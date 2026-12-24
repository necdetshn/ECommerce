using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly DataContext _context;
    public EfUnitOfWork(DataContext context)
    {
            _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
