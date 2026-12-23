using ECommerce.DataAccess.Interfaces;
using ECommerce.Entities.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ECommerce.DataAccess.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;
    public AuditInterceptor(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    // SavingChanges ve SavingChangesAsync için ortak method
    private void ApplyAudit(DbContext? context)
    {
        if (context == null)
            return;

        var now = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Europe/Istanbul");
        var userId = _currentUserService.UserId;

        // Interface ICreationAudit olanlarda add komutunda otomatik veri kaydı
        var createdEntries = context.ChangeTracker.Entries<ICreationAudit>();
        foreach (var entry in createdEntries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedByUserId = userId;
            }
            // add komutu hariç veri kabulu gerçekleşmeyecek (Update kontrolü)
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(x => x.CreatedAt).IsModified = false;
                entry.Property(x => x.CreatedByUserId).IsModified = false;
            }
        }

        // Modified yapılırsa otomatik veri kaydı
        var updateEntries = context.ChangeTracker.Entries<IUpdateAudit>();
        foreach (var entry in updateEntries)
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedByUserId = userId;
            }
        }
    }
}