using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class CreateCatalogItemRequest
{
    [Required(ErrorMessage = "SKU é obrigatório.")]
    [MaxLength(50, ErrorMessage = "SKU deve ter até 50 caracteres.")]
    [JsonPropertyName("sku")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nome é obrigatório.")]
    [MaxLength(200, ErrorMessage = "Nome deve ter até 200 caracteres.")]
    [JsonPropertyName("nome")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Descrição deve ter até 1000 caracteres.")]
    [JsonPropertyName("descricao")]
    public string? Description { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Preço unitário deve ser maior que 0.")]
    [JsonPropertyName("precoUnitario")]
    public decimal UnitPrice { get; set; }

    [JsonPropertyName("ativo")]
    public bool IsActive { get; set; } = true;
}