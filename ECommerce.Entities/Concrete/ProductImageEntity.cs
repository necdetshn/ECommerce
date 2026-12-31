using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Entities.Concrete;

[PrimaryKey(nameof(ProductId), nameof(FileId))]
public class ProductImageEntity : IEntity
{
    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;

    public Guid FileId { get; set; }
    public FileEntity File { get; set; } = null!;

    public int DisplayOrder { get; set; }
}