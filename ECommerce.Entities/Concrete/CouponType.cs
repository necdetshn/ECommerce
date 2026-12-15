using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class CouponType : BaseEntity
{
    public string Name { get; set; } = null!;
}