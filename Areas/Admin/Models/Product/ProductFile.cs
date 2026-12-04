using dotnet_Eticaret.Models;

namespace dotnet_Eticaret.Areas.Admin.Models.Product;

public class ProductFile
{
    public int ProductId { get; set; }
    public int FileId { get; set; }
    public bool IsCover { get; set; } = false;

    public dotnet_Eticaret.Models.Product Product { get; set; } = null!;
    public dotnet_Eticaret.Models.File File { get; set; } = null!;
}
