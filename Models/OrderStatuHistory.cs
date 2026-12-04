namespace dotnet_Eticaret.Models;

public class OrderStatuHistory
{
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int OrderStatuId { get; set; }
    public OrderStatu? OrderStatu { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}