using System.Net.Http.Headers;
using System.Net.Http.Json;
using StoreOrdersApi.Contracts;

public static class TestUtils
{
    public static void EnsureDefaultVersionHeader(HttpClient client)
    {
        if (client.DefaultRequestHeaders.Contains("x-api-version"))
            client.DefaultRequestHeaders.Remove("x-api-version");
        client.DefaultRequestHeaders.Add("x-api-version", "1.0");
    }

    public static async Task<PedidoDto?> CreateOrderAsync(HttpClient client)
    {
        var response = await client.PostAsync("/pedidos", content: null);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<PedidoDto>();
    }


    public static async Task<PedidoDto?> CloseOrderAsync(HttpClient client, Guid orderId)
    {
        var response = await client.PostAsync($"/pedidos/{orderId}/fechar", content: null);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<PedidoDto>();
    }

    public static async Task<ItemDto?> CreateCatalogItemAsync(HttpClient client, string sku, string nome, string descricao, decimal precoUnitario, bool ativo = true)
    {
        var req = new CreateCatalogItemRequest { Sku = sku, Name = nome, Description = descricao, UnitPrice = precoUnitario, IsActive = ativo };
        var resp = await client.PostAsJsonAsync("/itens", req);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<ItemDto>();
    }

    public static async Task<CustomerDto?> CreateCustomerAsync(HttpClient client, string nome, string? numero, string? cpf, string? endereco)
    {
        var req = new CreateCustomerRequest { Name = nome, Number = numero, Cpf = cpf, Address = endereco };
        var resp = await client.PostAsJsonAsync("/clientes", req);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<CustomerDto>();
    }

    public static async Task<SellerDto?> CreateSellerAsync(HttpClient client, string nome, DateTime birthDate, string cpf)
    {
        var req = new CreateSellerRequest { Name = nome, BirthDate = birthDate, Cpf = cpf };
        var resp = await client.PostAsJsonAsync("/vendedores", req);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<SellerDto>();
    }

    public static async Task<PedidoDto?> CreateOrderWithDetailsAsync(HttpClient client, string descricao, Guid clienteId, Guid vendedorId)
    {
        var req = new CreateOrderRequest { Descricao = descricao, ClienteId = clienteId, VendedorId = vendedorId };
        var resp = await client.PostAsJsonAsync("/pedidos", req);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<PedidoDto>();
    }

    public static async Task<PedidoDto?> AddCatalogItemToOrderAsync(HttpClient client, Guid orderId, Guid itemId, int quantidade)
    {
        var req = new AddCatalogItemToOrderRequest { ItemId = itemId, Quantity = quantidade };
        var resp = await client.PostAsJsonAsync($"/pedidos/{orderId}/itens/catalogo", req);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<PedidoDto>();
    }

    public static async Task<string> RegisterAndLoginManagerAsync(HttpClient client, string name, string email, string password)
    {
        var regReq = new RegisterManagerRequest { Name = name, Email = email, Password = password };
        await client.PostAsJsonAsync("/auth/register-manager", regReq);

        var loginReq = new LoginRequest { Email = email, Password = password };
        var loginResp = await client.PostAsJsonAsync("/auth/login", loginReq);
        loginResp.EnsureSuccessStatusCode();
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthResponse>();
        return auth!.Token;
    }

    public static async Task EnsureAuthenticatedManagerAsync(HttpClient client)
    {
        var token = await RegisterAndLoginManagerAsync(client, "Manager Teste", "manager@store.local", "StrongP@ssw0rd!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}