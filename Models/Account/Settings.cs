using System.ComponentModel.DataAnnotations;

namespace dotnet_Eticaret.Models.Account
{
    public class Settings
    {
        public int Id { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "{0} boş bırakılamaz")]
        [RegularExpression(@"^[a-zA-Z0-9çÇğĞıİöÖşŞüÜ]+$", ErrorMessage = "{0} sadece harf ve rakamlardan oluşabilir. Boşluk ve özel karakter kullanılamaz.")]    
        public string Name { get; set; } = null!;

        [Display(Name = "Email")]
        [Required(ErrorMessage = "{0} alanı boş bırakılamaz")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir {0} giriniz")]
        public string Email { get; set; } = null!;
    }
}