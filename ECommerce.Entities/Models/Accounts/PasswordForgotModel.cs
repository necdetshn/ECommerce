using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Accounts;

public class PasswordForgotModel
{
    [Display(Name = "E-Posta Adresi")]
    [Required(ErrorMessage = "{0} alanı boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Lütfen geçerli bir {0} giriniz.")]
    public string Email { get; set; } = null!;
}