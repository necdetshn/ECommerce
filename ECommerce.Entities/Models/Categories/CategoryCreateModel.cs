using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Categories;

public class CategoryCreateModel
{
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [MaxLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "URL alanı zorunludur.")]
    [MaxLength(100, ErrorMessage = "URL en fazla 100 karakter olabilir.")]
    public string Url { get; set; } = null!;

    [MaxLength(100, ErrorMessage = "Sınıf adı en fazla 100 karakter olabilir.")]
    public string? ClassName { get; set; }
}