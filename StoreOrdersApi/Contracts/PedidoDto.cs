using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class PedidoDto
{
    [JsonPropertyName("id")] public Guid Id { get; set; }
    [JsonPropertyName("criadoEm")] public DateTime CriadoEm { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = string.Empty;
    [JsonPropertyName("itens")] public List<PedidoItemDto> Itens { get; set; } = new();
    [JsonPropertyName("valorTotal")] public decimal ValorTotal { get; set; }

    [JsonPropertyName("descricao")] public string? Descricao { get; set; }
    [JsonPropertyName("clienteId")] public Guid? ClienteId { get; set; }
    [JsonPropertyName("clienteNome")] public string? ClienteNome { get; set; }
    [JsonPropertyName("vendedorId")] public Guid? VendedorId { get; set; }
    [JsonPropertyName("vendedorNome")] public string? VendedorNome { get; set; }
}