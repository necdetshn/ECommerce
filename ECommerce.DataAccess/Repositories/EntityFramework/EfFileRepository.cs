using ECommerce.DataAccess.Context;
using ECommerce.DataAccess.Interfaces.Repositories;
using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Files;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DataAccess.Repositories.EntityFramework;

public class EfFileRepository : EfRepository<FileEntity>, IFileRepository
{
    public EfFileRepository(DataContext context) : base(context) { }

    public Task<FileEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return base.GetIncludingDeletedAsync(
            x => x.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<FileListModel>> GetFileListAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ThenBy(f => f.Id)
            .Select(x => new FileListModel
            {
                Id = x.Id,
                OriginalName = x.OriginalName,
                ContentType = x.ContentType,
                WebRoute = x.WebRoute,
                FileSize = x.FileSize,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}
