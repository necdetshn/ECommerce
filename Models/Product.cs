using dotnet_Eticaret.Areas.Admin.Models.Account;

namespace dotnet_Eticaret.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Url { get; set; } = null!;
        public double Price { get; set; }
        public int Stock { get; set; } 
        public string? Image { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public bool IsHome { get; set; }
        public bool? IsOpportunity { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int SellerId { get; set; }
        public User? User { get; set; }
    }
}