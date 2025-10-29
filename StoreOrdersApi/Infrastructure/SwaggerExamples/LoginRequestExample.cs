using Swashbuckle.AspNetCore.Filters;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Infrastructure.SwaggerExamples;

public class LoginRequestExample : IExamplesProvider<LoginRequest>
{
    public LoginRequest GetExamples() => new()
    {
        Email = "admin@store.local",
        Password = "admin123"
    };
}