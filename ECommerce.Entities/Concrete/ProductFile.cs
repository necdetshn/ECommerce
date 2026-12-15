using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class ProductFile : IEntity
{
    public int ProductId { get; set; }
    public int FileId { get; set; }
    public bool IsCover { get; set; } = false;

    public Product Product { get; set; } = null!;
    public File File { get; set; } = null!;
}