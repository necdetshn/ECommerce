using ECommerce.DataAccess.Interfaces;

namespace ECommerce.DataAccess.Services;

public class DateTimeService : IDateTimeService
{
    private static readonly TimeZoneInfo TurkeyTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    public DateTime UtcNow => TimeProvider.System.GetUtcNow().UtcDateTime;
    public DateTime LocalNow => TimeZoneInfo.ConvertTimeFromUtc(UtcNow, TurkeyTimeZone);
}