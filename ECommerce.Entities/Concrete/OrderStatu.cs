using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class OrderStatus : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Image { get; set; } = null!;
}