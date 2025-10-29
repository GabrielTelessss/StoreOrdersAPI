using Swashbuckle.AspNetCore.Filters;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Infrastructure.SwaggerExamples;

public class UpdateCustomerRequestExample : IExamplesProvider<UpdateCustomerRequest>
{
    public UpdateCustomerRequest GetExamples()
    {
        return new UpdateCustomerRequest
        {
            Name = "João Silva",
            Number = "11 99999-0000",
            Cpf = "123.456.789-00",
            Address = "Rua A, 123"
        };
    }
}