using System;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class PedidoItemDto
{
    [JsonPropertyName("id")] public Guid Id { get; set; }
    [JsonPropertyName("nome")] public string Nome { get; set; } = string.Empty;
    [JsonPropertyName("precoUnitario")] public decimal PrecoUnitario { get; set; }
    [JsonPropertyName("quantidade")] public int Quantidade { get; set; }
}