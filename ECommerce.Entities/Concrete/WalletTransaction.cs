using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class WalletTransaction : BaseEntity, IHasCreatedAt
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    public decimal Amount { get; set; }
    public string? Description { get; set; } = "Hoşgeldin Cüzdan Hediyesi";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}