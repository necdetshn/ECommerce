using ECommerce.Entities.Enums;

namespace ECommerce.Entities.Models.Orders;

public class OrderListModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public PaymentMethod Method { get; set; }
    public OrderStatus Status { get; set; }
    public int ItemCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
