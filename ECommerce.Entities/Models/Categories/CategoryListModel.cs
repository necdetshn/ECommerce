namespace ECommerce.Entities.Models.Categories;

public class CategoryListModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? ClassName { get; set; }
    public string Url { get; set; } = null!;
    public int ProductCount { get; set; }
}