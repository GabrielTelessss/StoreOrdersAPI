using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreOrdersApi.Contracts;

public class AddCatalogItemToOrderRequest
{
    [Required(ErrorMessage = "ItemId é obrigatório.")]
    [JsonPropertyName("itemId")]
    public Guid ItemId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser pelo menos 1.")]
    [JsonPropertyName("quantidade")]
    public int Quantity { get; set; }
}