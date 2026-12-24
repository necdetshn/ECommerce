using ECommerce.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

public class FileEntity : BaseEntity<Guid>, ICreationAudit, ISoftDelete
{
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    [MaxLength(255)]
    public string OriginalName  { get; set; } = null!;

    [MaxLength(255)]
    public string FileName { get; set; } = null!;

    [MaxLength(20)]
    public string Extension { get; set; } = null!;

    [MaxLength(150)]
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