namespace ECommerce.Entities.Base;

public interface IUpdateAudit
{
    DateTime? UpdatedAt { get; set; }
    Guid? UpdatedByUserId { get; set; }
}