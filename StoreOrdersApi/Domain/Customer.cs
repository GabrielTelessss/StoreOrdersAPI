using System.ComponentModel.DataAnnotations;

namespace StoreOrdersApi.Domain;

public class Customer : IAuditableEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Number { get; set; }

    [MaxLength(14)] // CPF format ###.###.###-## or numeric
    public string? Cpf { get; set; }

    [MaxLength(300)]
    public string? Address { get; set; }

    // Campos de auditoria
    public DateTime CriadoEm { get; set; }
    public DateTime? AtualizadoEm { get; set; }
    public string? CriadoPor { get; set; }
    public string? AtualizadoPor { get; set; }
}