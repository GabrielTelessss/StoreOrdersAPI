using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class UpdateItemRequest
{
    [Required(ErrorMessage = "Nome é obrigatório.")]
    [MaxLength(200, ErrorMessage = "Nome deve ter até 200 caracteres.")]
    [JsonPropertyName("nome")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Preço unitário deve ser maior que 0.")]
    [JsonPropertyName("precoUnitario")]
    public decimal UnitPrice { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser pelo menos 1.")]
    [JsonPropertyName("quantidade")]
    public int Quantity { get; set; }
}