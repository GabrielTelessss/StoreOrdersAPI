using System;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class SellerDto
{
    [JsonPropertyName("id")] public Guid Id { get; set; }
    [JsonPropertyName("nome")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("dataNascimento")] public DateTime BirthDate { get; set; }
    [JsonPropertyName("cpf")] public string Cpf { get; set; } = string.Empty;
}