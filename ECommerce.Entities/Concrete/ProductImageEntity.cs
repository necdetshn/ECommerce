using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class ProductImageEntity : IEntity
{
    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public Guid FileId { get; set; }
    public FileEntity File { get; set; } = null!;
}