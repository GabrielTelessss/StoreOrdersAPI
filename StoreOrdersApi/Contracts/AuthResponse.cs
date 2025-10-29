using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class AuthResponse
{
    [JsonPropertyName("token")] public string Token { get; set; } = string.Empty;
    [JsonPropertyName("expiraEm")] public DateTime ExpiresAt { get; set; }
}