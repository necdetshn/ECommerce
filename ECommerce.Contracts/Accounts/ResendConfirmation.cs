using System.ComponentModel.DataAnnotations;

namespace ECommerce.Contracts.Accounts;

public class ResendConfirmation
{
    [Display(Name = "E-Posta Adresi")]
    [Required(ErrorMessage = "{0} alanı boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Lütfen geçerli bir {0} giriniz.")]
    public string Email { get; set; } = null!;
}