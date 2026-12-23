namespace ECommerce.DataAccess.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
}