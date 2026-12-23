using ECommerce.DataAccess.Interfaces;
using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ECommerce.DataAccess.Interceptors;

public class SoftDeleteInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;
    public SoftDeleteInterceptor(
        ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplySoftDelete(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ApplySoftDelete(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplySoftDelete(DbContext? context)
    {
        if (context == null)
            return;

        var now = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Europe/Istanbul");
        var userId = _currentUserService.UserId;

        var deleteEntries = context.ChangeTracker.Entries<ISoftDelete>().Where(x => x.State == EntityState.Deleted).ToList();
        foreach (var entry in deleteEntries)
        {
            entry.State = EntityState.Unchanged;

            entry.Entity.IsDeleted = true;
            entry.Entity.DeletedAt = now;
            entry.Entity.DeletedByUserId = userId;

            entry.Property(x => x.IsDeleted).IsModified = true;
            entry.Property(x => x.DeletedAt).IsModified = true;
            entry.Property(x => x.DeletedByUserId).IsModified = true;
            
        }
    }
}