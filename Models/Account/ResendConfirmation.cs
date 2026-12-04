using System.ComponentModel.DataAnnotations;

namespace dotnet_Eticaret.Models.Account;

public class ResendConfirmation
{
    [Display(Name = "E-Posta Adresi")]
    [Required(ErrorMessage = "{0} alanı boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Lütfen geçerli bir {0} giriniz.")]
    public string Email { get; set; } = null!;
}

