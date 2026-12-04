namespace dotnet_Eticaret.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? ClassName { get; set; }
        public string Url { get; set; } = null!;
        public int? SellerId { get; set; }=null;
    }
}