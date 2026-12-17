namespace ECommerce.Entities.Base;

public interface ICreationAudit
{
    DateTime CreatedAt { get; set; }
    Guid? CreatedByUserId { get; set; }
}
