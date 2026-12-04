using System.ComponentModel.DataAnnotations;

namespace dotnet_Eticaret.Areas.Admin.Models.Category
{
    public class CategoryEditModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Kategori Adı Zorunludur")]
        public string Name { get; set; } = null!;
        public string? ClassName { get; set; }
        public string Url { get; set; } = null!;
    }
}