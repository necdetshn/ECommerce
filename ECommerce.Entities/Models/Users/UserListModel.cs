using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Users;

public class UserListModel 
{
    public Guid Id { get; set; }

    [Display(Name = "Kullanıcı adı")]
    public string Name { get; set; } = null!;

    [Display(Name = "Email")]
    public string Email { get; set; } = null!;
    
    [Display(Name = "Hesap bakiyesi")]
    public decimal Wallet { get; set; }

    public bool IsEmailConfirmed { get; set; }
    public List<string> Roles { get; set; } = [];
}