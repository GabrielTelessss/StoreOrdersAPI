using Swashbuckle.AspNetCore.Filters;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Infrastructure.SwaggerExamples;

public class CustomerDtoExample : IExamplesProvider<CustomerDto>
{
    public CustomerDto GetExamples() => new()
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
        Name = "João Silva",
        Number = "11 99999-0000",
        Cpf = "123.456.789-00",
        Address = "Rua A, 123"
    };
}