using Swashbuckle.AspNetCore.Filters;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Infrastructure.SwaggerExamples;

public class AuthResponseExample : IExamplesProvider<AuthResponse>
{
    public AuthResponse GetExamples() => new()
    {
        Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
        ExpiresAt = DateTime.UtcNow.AddHours(8)
    };
}