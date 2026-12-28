using ECommerce.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ECommerce.DataAccess.Interceptors;

public abstract class BaseInterceptor : SaveChangesInterceptor
{
    protected readonly ICurrentUserService _currentUserService;
    protected readonly IDateTimeService _dateTimeService;
    protected BaseInterceptor(
        ICurrentUserService currentUserService,
        IDateTimeService dateTimeService)
    {
        _currentUserService = currentUserService;
        _dateTimeService = dateTimeService;
    }
}
