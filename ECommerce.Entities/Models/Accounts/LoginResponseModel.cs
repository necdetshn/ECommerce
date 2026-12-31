namespace ECommerce.Entities.Models.Accounts;

public class LogInResponseModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public List<string> Roles { get; set; } = [];
}