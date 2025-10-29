using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class CreateSellerRequest
{
    [Required]
    [JsonPropertyName("nome")] public string Name { get; set; } = string.Empty;

    [Required]
    [JsonPropertyName("dataNascimento")] public DateTime BirthDate { get; set; }

    [Required]
    [JsonPropertyName("cpf")] public string Cpf { get; set; } = string.Empty;
}