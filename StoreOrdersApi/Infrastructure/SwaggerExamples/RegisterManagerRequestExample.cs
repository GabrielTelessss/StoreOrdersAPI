using Swashbuckle.AspNetCore.Filters;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Infrastructure.SwaggerExamples;

public class RegisterManagerRequestExample : IExamplesProvider<RegisterManagerRequest>
{
    public RegisterManagerRequest GetExamples() => new()
    {
        Name = "Admin",
        Email = "admin@store.local",
        Password = "admin123"
    };
}