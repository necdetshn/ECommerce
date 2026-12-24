using System.ComponentModel.DataAnnotations;
using ECommerce.Entities.Base;

namespace ECommerce.Entities.Concrete;

public class SavedCardEntity : IEntity, ICreationAudit
{
    [Key]
    [Required]
    [RegularExpression(@"[0-9]{16}")]
    public string? CardNumber { get; set; }

    [Required]
    public string? CardHolder { get; set; }

    [Required]
    [RegularExpression(@"(0[1-9]|1[0-2])/[0-9]{2}")]
    public string? CardExpire { get; set; }

    [Required]
    [RegularExpression(@"[0-9]{3,4}")]
    public string? CardCvv { get; set; }

    public bool Use3DSecure { get; set; }

    public DateTime CreatedAt { get; set; } 
    public Guid? CreatedByUserId { get; set; }
}