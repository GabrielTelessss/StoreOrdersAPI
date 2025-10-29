using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class ListaPaginada<T>
{
    [JsonPropertyName("itens")] public IReadOnlyList<T> Itens { get; set; } = Array.Empty<T>();
    [JsonPropertyName("total")] public int Total { get; set; }
    [JsonPropertyName("pagina")] public int Pagina { get; set; }
    [JsonPropertyName("tamanhoPagina")] public int TamanhoPagina { get; set; }
}