using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class FileEntity : BaseEntity<Guid>, ICreationAudit, ISoftDelete
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public string OriginalName  { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string Extension { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string DiskPath { get; set; } = null!;
    public string WebRoute { get; set; } = null!;
    public long FileSize { get; set; }
    

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
}