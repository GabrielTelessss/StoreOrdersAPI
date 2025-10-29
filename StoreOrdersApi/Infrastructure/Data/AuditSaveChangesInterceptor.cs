using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using StoreOrdersApi.Application;
using StoreOrdersApi.Domain;

namespace StoreOrdersApi.Infrastructure.Data;

public class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUser;

    public AuditSaveChangesInterceptor(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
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

    private void ApplyAudit(DbContext? context)
    {
        if (context is null) return;

        var userId = _currentUser.GetCurrentUserId();
        var userName = _currentUser.GetCurrentUserName();
        var actor = userId ?? userName; // usa ID se disponível, senão nome
        var now = DateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CriadoEm = now;
                entry.Entity.CriadoPor = actor;
                entry.Entity.AtualizadoEm = null;
                entry.Entity.AtualizadoPor = null;
            }
            else if (entry.State == EntityState.Modified)
            {
                // Não altera CriadoEm/CriadoPor
                entry.Entity.AtualizadoEm = now;
                entry.Entity.AtualizadoPor = actor;

                // Evita marcar CriadoEm/CriadoPor como modificados se por acaso foram alterados
                SetPropertyUnmodified(entry, nameof(IAuditableEntity.CriadoEm));
                SetPropertyUnmodified(entry, nameof(IAuditableEntity.CriadoPor));
            }
        }
    }

    private static void SetPropertyUnmodified(EntityEntry entry, string propertyName)
    {
        var prop = entry.Property(propertyName);
        if (prop is not null)
        {
            prop.IsModified = false;
        }
    }
}