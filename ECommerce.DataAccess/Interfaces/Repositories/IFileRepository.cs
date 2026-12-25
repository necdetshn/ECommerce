using ECommerce.Entities.Concrete;
using ECommerce.Entities.Models.Files;

namespace ECommerce.DataAccess.Interfaces.Repositories;

public interface IFileRepository : IRepository<FileEntity>
{
    Task<FileEntity?> GetIncludingDeletedAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FileListModel>> GetFileListAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}