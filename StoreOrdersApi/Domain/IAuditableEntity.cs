namespace StoreOrdersApi.Domain;

/// <summary>
/// Interface para entidades que devem ser auditadas automaticamente
/// </summary>
public interface IAuditableEntity
{
    /// <summary>
    /// Data e hora de criação do registro
    /// </summary>
    DateTime CriadoEm { get; set; }

    /// <summary>
    /// Data e hora da última atualização do registro
    /// </summary>
    DateTime? AtualizadoEm { get; set; }

    /// <summary>
    /// Identificador do usuário que criou o registro
    /// </summary>
    string? CriadoPor { get; set; }

    /// <summary>
    /// Identificador do usuário que fez a última atualização
    /// </summary>
    string? AtualizadoPor { get; set; }
}