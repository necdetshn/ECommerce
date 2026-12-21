using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Categories;

public class CategoryCreateModel
{
    [Required(ErrorMessage = "Kategori Adı Zorunludur")]
    public string Name { get; set; } = null!;

    public string? ClassName { get; set; }
    public string? Url { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Guid? CreatedByUserId { get; set; }
}