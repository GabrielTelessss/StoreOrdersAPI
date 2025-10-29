using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using StoreOrdersApi.Contracts;

public class OrdersControllerIntegrationTests
{
    private class DevWebAppFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
        }
    }


    [Fact]
    public async Task Swagger_Exposed_In_Development()
    {
        using var factory = new DevWebAppFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/index.html");
        Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Redirect);
    }

    [Fact]
    public async Task List_Pagination_Returns_Correct_Totals()
    {
        using var factory = new DevWebAppFactory();
        using var client = factory.CreateClient();

        await TestUtils.EnsureAuthenticatedManagerAsync(client);
        TestUtils.EnsureDefaultVersionHeader(client);

        var o1 = await TestUtils.CreateOrderAsync(client);
        var o2 = await TestUtils.CreateOrderAsync(client);
        var o3 = await TestUtils.CreateOrderAsync(client);
        Assert.NotNull(o1);
        Assert.NotNull(o2);
        Assert.NotNull(o3);

        var itemA = await TestUtils.CreateCatalogItemAsync(client, "SKU-PAGINACAO-A", "Produto A", "Desc A", 10m, true);
        var itemB = await TestUtils.CreateCatalogItemAsync(client, "SKU-PAGINACAO-B", "Produto B", "Desc B", 20m, true);
        var itemC = await TestUtils.CreateCatalogItemAsync(client, "SKU-PAGINACAO-C", "Produto C", "Desc C", 30m, true);
        Assert.NotNull(itemA);
        Assert.NotNull(itemB);
        Assert.NotNull(itemC);

        await TestUtils.AddCatalogItemToOrderAsync(client, o1!.Id, itemA!.Id, quantidade: 1);
        await TestUtils.AddCatalogItemToOrderAsync(client, o2!.Id, itemB!.Id, quantidade: 2);
        await TestUtils.AddCatalogItemToOrderAsync(client, o3!.Id, itemC!.Id, quantidade: 3);

        await TestUtils.CloseOrderAsync(client, o2.Id);

        var page1 = await client.GetFromJsonAsync<ListaPaginada<PedidoDto>>("/pedidos?page=1&pageSize=2");
        Assert.NotNull(page1);
        Assert.Equal(2, page1!.TamanhoPagina);
        Assert.Equal(1, page1.Pagina);
        Assert.True(page1.Total >= 3);
        Assert.Equal(2, page1.Itens.Count);

        var page2 = await client.GetFromJsonAsync<ListaPaginada<PedidoDto>>("/pedidos?page=2&pageSize=2");
        Assert.NotNull(page2);
        Assert.Equal(2, page2!.TamanhoPagina);
        Assert.Equal(2, page2.Pagina);
        Assert.True(page2.Total >= 3);
        Assert.True(page2.Itens.Count >= 1);
    }

    [Fact]
    public async Task List_Filter_By_Status_Open_And_Closed()
    {
        using var factory = new DevWebAppFactory();
        using var client = factory.CreateClient();

        await TestUtils.EnsureAuthenticatedManagerAsync(client);
        TestUtils.EnsureDefaultVersionHeader(client);

        var o1 = await TestUtils.CreateOrderAsync(client);
        var o2 = await TestUtils.CreateOrderAsync(client);
        var o3 = await TestUtils.CreateOrderAsync(client);
        Assert.NotNull(o1);
        Assert.NotNull(o2);
        Assert.NotNull(o3);

        var item = await TestUtils.CreateCatalogItemAsync(client, "SKU-FILTRO-001", "Produto Filtro", "Desc", 15m, true);
        Assert.NotNull(item);

        await TestUtils.AddCatalogItemToOrderAsync(client, o1!.Id, item!.Id, quantidade: 1);
        await TestUtils.AddCatalogItemToOrderAsync(client, o2!.Id, item!.Id, quantidade: 2);
        await TestUtils.AddCatalogItemToOrderAsync(client, o3!.Id, item!.Id, quantidade: 3);

        await TestUtils.CloseOrderAsync(client, o3.Id);

        var open = await client.GetFromJsonAsync<ListaPaginada<PedidoDto>>("/pedidos?status=Aberto&page=1&pageSize=10");
        Assert.NotNull(open);
        Assert.True(open!.Itens.All(p => p.Status == "Aberto"));
        Assert.True(open.Total >= 2);

        var closed = await client.GetFromJsonAsync<ListaPaginada<PedidoDto>>("/pedidos?status=Fechado&page=1&pageSize=10");
        Assert.NotNull(closed);
        Assert.True(closed!.Itens.All(p => p.Status == "Fechado"));
        Assert.True(closed.Total >= 1);
    }

    [Fact]
    public async Task Delete_Item_Linked_To_Closed_Order_Returns_400_With_Specific_Code()
    {
        using var factory = new DevWebAppFactory();
        using var client = factory.CreateClient();
        TestUtils.EnsureDefaultVersionHeader(client);
        await TestUtils.EnsureAuthenticatedManagerAsync(client);

        var item = await TestUtils.CreateCatalogItemAsync(client, "SKU-PRETA-001", "Camiseta Preta", "Camiseta básica preta", 59.9m, true);
        Assert.NotNull(item);

        var customer = await TestUtils.CreateCustomerAsync(client, "Cliente Teste", "123", "12345678900", "Rua Teste, 123");
        var seller = await TestUtils.CreateSellerAsync(client, "Vendedor Teste", DateTime.UtcNow.AddYears(-30), "98765432100");
        Assert.NotNull(customer);
        Assert.NotNull(seller);

        var order = await TestUtils.CreateOrderWithDetailsAsync(client, "Pedido de teste com item do catálogo", customer!.Id, seller!.Id);
        Assert.NotNull(order);

        var withItem = await TestUtils.AddCatalogItemToOrderAsync(client, order!.Id, item!.Id, quantidade: 2);
        Assert.NotNull(withItem);
        Assert.Equal(2, withItem!.Itens.First().Quantidade);

        var closed = await TestUtils.CloseOrderAsync(client, order.Id);
        Assert.NotNull(closed);
        Assert.Equal("Fechado", closed!.Status);
        Assert.True(closed.ValorTotal > 0);

        var delResp = await client.DeleteAsync($"/itens/{item.Id}");

        Assert.Equal(HttpStatusCode.BadRequest, delResp.StatusCode);
        var error = await delResp.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(error);
        Assert.Equal("ItemLinkedToClosedOrders", error!.Code);
        Assert.Contains("vinculado a pedidos fechados", error.Message);
    }

    [Fact]
    public async Task Delete_Item_Not_Linked_Returns_204()
    {
        using var factory = new DevWebAppFactory();
        using var client = factory.CreateClient();
        TestUtils.EnsureDefaultVersionHeader(client);
        await TestUtils.EnsureAuthenticatedManagerAsync(client);

        var item = await TestUtils.CreateCatalogItemAsync(client, "SKU-AZUL-001", "Camiseta Azul", "Camiseta básica azul", 49.9m, true);
        Assert.NotNull(item);

        var delResp = await client.DeleteAsync($"/itens/{item!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delResp.StatusCode);
    }
}