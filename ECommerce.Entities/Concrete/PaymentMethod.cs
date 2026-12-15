using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class PaymentMethod : BaseEntity
{
    public string Name { get; set; } = null!;
}