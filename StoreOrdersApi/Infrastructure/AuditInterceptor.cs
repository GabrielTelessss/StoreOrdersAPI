using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using StoreOrdersApi.Application;
using StoreOrdersApi.Domain;

namespace StoreOrdersApi.Infrastructure;

/// <summary>
/// Interceptor do Entity Framework para auditoria automática de entidades
/// </summary>
public class AuditInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;

    public AuditInterceptor(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Intercepta as operações de SaveChanges para aplicar auditoria
    /// </summary>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyAuditInformation(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <summary>
    /// Intercepta as operações de SaveChangesAsync para aplicar auditoria
    /// </summary>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, 
        InterceptionResult<int> result, 
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    /// <summary>
    /// Aplica informações de auditoria às entidades que implementam IAuditableEntity
    /// </summary>
    private void ApplyAuditInformation(DbContext? context)
    {
        if (context == null) return;

        var currentUserId = _currentUserService.GetCurrentUserId();
        var currentUserName = _currentUserService.GetCurrentUserName();
        var currentTime = DateTime.UtcNow;

        // Identifica o usuário para auditoria (prioriza ID, depois nome, senão "Sistema")
        var auditUser = currentUserId ?? currentUserName ?? "Sistema";

        foreach (var entry in context.ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    // Para novos registros, define CriadoEm e CriadoPor
                    entry.Entity.CriadoEm = currentTime;
                    entry.Entity.CriadoPor = auditUser;
                    break;

                case EntityState.Modified:
                    // Para registros modificados, define AtualizadoEm e AtualizadoPor
                    // Preserva os valores originais de criação
                    entry.Property(e => e.CriadoEm).IsModified = false;
                    entry.Property(e => e.CriadoPor).IsModified = false;
                    
                    entry.Entity.AtualizadoEm = currentTime;
                    entry.Entity.AtualizadoPor = auditUser;
                    break;

                case EntityState.Deleted:
                    // Para soft delete, poderia ser implementado aqui
                    // Por enquanto, mantém o comportamento padrão de exclusão física
                    break;
            }
        }
    }
}