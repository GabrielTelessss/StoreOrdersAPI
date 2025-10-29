using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class RegisterManagerRequest
{
    [JsonPropertyName("nome")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("email")] public string Email { get; set; } = string.Empty;
    [JsonPropertyName("senha")] public string Password { get; set; } = string.Empty;
}