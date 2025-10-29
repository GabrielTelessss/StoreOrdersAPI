using System.ComponentModel.DataAnnotations;
using StoreOrdersApi.Domain;

namespace StoreOrdersApi.Contracts
{
    public class UpdateOrderRequest
    {
        [Required]
        public OrderStatus Status { get; set; }
    }
}