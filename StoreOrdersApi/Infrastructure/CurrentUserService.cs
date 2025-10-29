using System.Security.Claims;
using StoreOrdersApi.Application;

namespace StoreOrdersApi.Infrastructure;

/// <summary>
/// Implementação do serviço para obter informações do usuário atual
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Obtém o identificador do usuário atual a partir do token JWT
    /// </summary>
    public string? GetCurrentUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
            return null;

        // Tenta obter o ID do usuário de diferentes claims possíveis
        return user.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
               user.FindFirst("sub")?.Value ??
               user.FindFirst("id")?.Value;
    }

    /// <summary>
    /// Obtém o nome do usuário atual a partir do token JWT
    /// </summary>
    public string? GetCurrentUserName()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
            return null;

        // Tenta obter o nome do usuário de diferentes claims possíveis
        return user.FindFirst(ClaimTypes.Name)?.Value ??
               user.FindFirst("name")?.Value ??
               user.FindFirst("username")?.Value ??
               user.Identity.Name;
    }
}