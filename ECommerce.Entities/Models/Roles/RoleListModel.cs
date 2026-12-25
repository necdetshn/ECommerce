namespace ECommerce.Entities.Models.Roles;

public class RoleListModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int UserCount { get; set; }
}
