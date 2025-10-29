namespace StoreOrdersApi.Contracts
{
    public class UpdateCustomerRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}