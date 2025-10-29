using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class CreateCustomerRequest
{
    [Required]
    [JsonPropertyName("nome")] public string Name { get; set; } = string.Empty;

    [JsonPropertyName("numero")] public string? Number { get; set; }

    [JsonPropertyName("cpf")] public string? Cpf { get; set; }

    [JsonPropertyName("endereco")] public string? Address { get; set; }
}