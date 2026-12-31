using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Accounts;

public class EmailResendConfirmationModel
{
    [Display(Name = "Kullanıcı Adı veya E-Posta")]
    [Required(ErrorMessage = "{0} alanı boş bırakılamaz.")]
    
    public string UserNameOrEmail { get; set; } = null!;
}