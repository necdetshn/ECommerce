namespace ECommerce.Entities.Models.Files;

public class FileListModel
{
    public Guid Id { get; set; }
    public string OriginalName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string WebRoute { get; set; } = null!;
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
}
