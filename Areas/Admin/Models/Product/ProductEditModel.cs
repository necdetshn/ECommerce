using System.ComponentModel.DataAnnotations;

namespace dotnet_Eticaret.Areas.Admin.Models.Product;

public class ProductEditModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün Adı zorunludur.")]
    public string Name { get; set; } = null!;

    public string? Url { get; set; }

    [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    public double? Price { get; set; }

    [Required(ErrorMessage = "Stok miktarı zorunludur.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stok miktarı 0 veya daha büyük olmalıdır.")]
    public int Stock { get; set; }

    public string? Image { get; set; }

    public string? Exception { get; set; }

    public bool IsActive { get; set; }

    public bool IsHome { get; set; }

    public bool IsOpportunity { get; set; }

    [Required(ErrorMessage = "Lütfen bir kategori seçiniz.")]
    public int? CategoryId { get; set; }
}
