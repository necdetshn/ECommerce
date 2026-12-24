using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Base;

public abstract class BaseEntity<T> : IEntity
{
    [Key]
    public T Id { get; set; } = default!;
}