using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class ProductImage : IEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public Guid FileId { get; set; }
    public File File { get; set; } = null!;
}