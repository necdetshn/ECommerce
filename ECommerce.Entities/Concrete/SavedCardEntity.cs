using System.ComponentModel.DataAnnotations;
using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class SavedCardEntity : IEntity, ICreationAudit
{
    [Key]
    public string CardNumber { get; set; } = null!;

    public string CardHolder { get; set; } = null!;

    public string CardExpire { get; set; } = null!;

    public string CardCvv { get; set; } = null!;

    public bool Use3DSecure { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
}