using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class File : BaseEntity
{
    public int UserId { get; set; }
    public string OriginalName  { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string Extension { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string DiskPath { get; set; } = null!;
    public string WebRoute { get; set; } = null!;
    public long FileSize { get; set; } 
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}