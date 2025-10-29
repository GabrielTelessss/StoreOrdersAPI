using System;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class ItemDto
{
    [JsonPropertyName("id")] public Guid Id { get; set; }
    [JsonPropertyName("sku")] public string Sku { get; set; } = string.Empty;
    [JsonPropertyName("nome")] public string Nome { get; set; } = string.Empty;
    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("precoUnitario")] public decimal PrecoUnitario { get; set; }
    [JsonPropertyName("ativo")] public bool Ativo { get; set; }
    [JsonPropertyName("criadoEm")] public DateTime CriadoEm { get; set; }
    [JsonPropertyName("atualizadoEm")] public DateTime? AtualizadoEm { get; set; }
}