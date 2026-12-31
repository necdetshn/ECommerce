using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Products;

public class ProductEditModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [MaxLength(200, ErrorMessage = "Ürün adı en fazla 200 karakter olabilir.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "URL alanı zorunludur.")]
    [StringLength(100, ErrorMessage = "URL en fazla 100 karakter olabilir.")]
    public string Url { get; set; } = null!;

    [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Stok miktarı zorunludur.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stok miktarı 0 veya daha büyük olmalıdır.")]
    public int Stock { get; set; }
    public string? Description { get; set; }

    public bool IsActive { get; set; }
    public bool IsHome { get; set; }
    public bool IsOpportunity { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    public Guid? CategoryId { get; set; }
    public List<IFormFile>? Images { get; set; }
}