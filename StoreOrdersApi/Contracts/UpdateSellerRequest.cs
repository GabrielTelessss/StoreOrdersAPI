using System;

namespace StoreOrdersApi.Contracts
{
    public class UpdateSellerRequest
    {
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Cpf { get; set; } = string.Empty;
    }
}