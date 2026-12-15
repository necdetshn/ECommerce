using ECommerce.Entities.Abstract;

namespace ECommerce.Entities.Concrete;

public class Category : BaseEntity, IHasCreatedAt
{
    public string Name { get; set; } = null!;
    public string? ClassName { get; set; }
    public string Url { get; set; } = null!;
    public int? SellerId { get; set; }=null;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}