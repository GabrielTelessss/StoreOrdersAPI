using System;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class UpdateOrderDetailsRequest
{
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }

    [JsonPropertyName("clienteId")] public Guid? ClienteId { get; set; }

    [JsonPropertyName("vendedorId")] public Guid? VendedorId { get; set; }
}