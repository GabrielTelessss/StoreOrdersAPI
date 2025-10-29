using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class CreateOrderRequest
{
    [Required]
    [JsonPropertyName("descricao")] public string Descricao { get; set; } = string.Empty;

    [JsonPropertyName("clienteId")] public Guid ClienteId { get; set; }
    [JsonPropertyName("vendedorId")] public Guid VendedorId { get; set; }
}