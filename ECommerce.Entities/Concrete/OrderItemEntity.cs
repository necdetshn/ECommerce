using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Concrete;

[PrimaryKey(nameof(OrderId), nameof(ProductId))]
public class OrderItemEntity : IEntity
{
    public Guid OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;

    public Guid ProductId { get; set; }
    public ProductEntity Product { get; set; } = null!;
    

    [MaxLength(200)]
    public string ProductName { get; set; } = null!;

    [Precision(18, 2)]
    public decimal ProductPrice { get; set; }

    public int Quantity { get; set; }
}