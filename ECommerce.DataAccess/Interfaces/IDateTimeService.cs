namespace ECommerce.DataAccess.Interfaces;

public interface IDateTimeService
{
    DateTime LocalNow { get; }
    DateTime UtcNow { get; }
}