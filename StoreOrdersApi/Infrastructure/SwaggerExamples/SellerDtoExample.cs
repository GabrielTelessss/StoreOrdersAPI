using Swashbuckle.AspNetCore.Filters;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Infrastructure.SwaggerExamples;

public class SellerDtoExample : IExamplesProvider<SellerDto>
{
    public SellerDto GetExamples() => new()
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
        Name = "Maria Souza",
        BirthDate = new DateTime(1990, 5, 10),
        Cpf = "987.654.321-00"
    };
}