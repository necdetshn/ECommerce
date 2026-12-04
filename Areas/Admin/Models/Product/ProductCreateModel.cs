using System.ComponentModel.DataAnnotations;

namespace dotnet_Eticaret.Areas.Admin.Models.Product;

public class ProductCreateModel
{
    [Required(ErrorMessage = "Ürün Adı zorunludur.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Url alanı zorunludur.")]
    public string Url { get; set; } = null!;

    [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    public double? Price { get; set; }

    [Required(ErrorMessage = "Stok miktarı zorunludur.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stok miktarı 0 veya daha büyük olmalıdır.")]
    public int Stock { get; set; }
    public string? Exception { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsHome { get; set; }

    public bool IsOpportunity { get; set; }

    [Required(ErrorMessage = "Lütfen bir kategori seçiniz.")]
    public int? CategoryId { get; set; }
    public List<IFormFile>? Images { get; set; }
}
