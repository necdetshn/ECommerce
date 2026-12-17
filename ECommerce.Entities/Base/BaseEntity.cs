namespace ECommerce.Entities.Base;

public abstract class BaseEntity<T> : IEntity
{
    public T Id { get; set; }
}