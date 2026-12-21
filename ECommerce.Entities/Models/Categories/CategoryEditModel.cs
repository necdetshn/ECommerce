using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Categories;
public class CategoryEditModel
{
    public int Id { get; set; }
        
    [Required(ErrorMessage = "Kategori Adı Zorunludur")]
    public string Name { get; set; } = null!;
    public string? ClassName { get; set; }
    public string Url { get; set; } = null!;
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }
}