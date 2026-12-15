using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class Order : BaseEntity
{
    public int UserId { get; set; }
    public User? User { get; set; }
    public int PaymentMethodId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int OrderStatuId { get; set; }
    public OrderStatus OrderStatu { get; set; } = null!;
    public int? IyzicoPaymentId { get; set; }
}