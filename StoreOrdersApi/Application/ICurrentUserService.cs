namespace StoreOrdersApi.Application;

/// <summary>
/// Interface para obter informações do usuário atual
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Obtém o identificador do usuário atual
    /// </summary>
    /// <returns>ID do usuário atual ou null se não autenticado</returns>
    string? GetCurrentUserId();

    /// <summary>
    /// Obtém o nome do usuário atual
    /// </summary>
    /// <returns>Nome do usuário atual ou null se não autenticado</returns>
    string? GetCurrentUserName();
}