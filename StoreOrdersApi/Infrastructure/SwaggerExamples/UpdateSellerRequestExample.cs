using Swashbuckle.AspNetCore.Filters;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Infrastructure.SwaggerExamples;

public class UpdateSellerRequestExample : IExamplesProvider<UpdateSellerRequest>
{
    public UpdateSellerRequest GetExamples()
    {
        return new UpdateSellerRequest
        {
            Name = "Maria Souza",
            BirthDate = new DateTime(1990, 5, 10),
            Cpf = "987.654.321-00"
        };
    }
}