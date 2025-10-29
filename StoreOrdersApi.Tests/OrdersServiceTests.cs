using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StoreOrdersApi.Application;
using StoreOrdersApi.Domain;
using StoreOrdersApi.Infrastructure.Data;
using Xunit;

namespace StoreOrdersApi.Tests;

public class OrdersServiceTests
{
    private AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options);
    }

    private OrdersService CreateService(AppDbContext ctx) => new OrdersService(ctx);

    [Fact]
    public async Task CreateOrder_StartsOpen_WithTimestamp()
    {
        using var ctx = CreateContext(Guid.NewGuid().ToString());
        var service = CreateService(ctx);

        var order = await service.CreateOrderAsync();

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal(OrderStatus.Open, order.Status);
        Assert.True(order.CriadoEm <= DateTime.UtcNow.AddSeconds(1));
    }

    [Fact]
    public async Task AddItem_AddsAndPersistsItem()
    {
        using var ctx = CreateContext(Guid.NewGuid().ToString());
        var service = CreateService(ctx);
        var order = await service.CreateOrderAsync();

        var catalogItem = new Item { Sku = "SKU-TEST-001", Name = "Produto", UnitPrice = 10m, IsActive = true };
        ctx.Items.Add(catalogItem);
        await ctx.SaveChangesAsync();

        var updated = await service.AddItemFromCatalogAsync(order.Id, catalogItem.Id, 2);

        Assert.Single(updated.Items);
        var item = updated.Items.Single();
        Assert.Equal("Produto", item.Name);
        Assert.Equal(10m, item.UnitPrice);
        Assert.Equal(2, item.Quantity);

        var got = await service.GetOrderAsync(order.Id);
        Assert.NotNull(got);
        Assert.Single(got!.Items);
    }

    [Fact]
    public async Task CloseOrder_WithoutItems_Throws()
    {
        using var ctx = CreateContext(Guid.NewGuid().ToString());
        var service = CreateService(ctx);
        var order = await service.CreateOrderAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CloseOrderAsync(order.Id));
    }

    [Fact]
    public async Task CloseOrder_WithItems_SetsClosed()
    {
        using var ctx = CreateContext(Guid.NewGuid().ToString());
        var service = CreateService(ctx);
        var order = await service.CreateOrderAsync();
        var catalogItem = new Item { Sku = "SKU-TEST-002", Name = "Produto", UnitPrice = 10m, IsActive = true };
        ctx.Items.Add(catalogItem);
        await ctx.SaveChangesAsync();
        await service.AddItemFromCatalogAsync(order.Id, catalogItem.Id, 1);

        var closed = await service.CloseOrderAsync(order.Id);
        Assert.Equal(OrderStatus.Closed, closed.Status);
    }

    [Fact]
    public async Task RemoveItem_RemovesFromOrder()
    {
        using var ctx = CreateContext(Guid.NewGuid().ToString());
        var service = CreateService(ctx);
        var order = await service.CreateOrderAsync();
        var catalogItem = new Item { Sku = "SKU-TEST-003", Name = "P1", UnitPrice = 5m, IsActive = true };
        ctx.Items.Add(catalogItem);
        await ctx.SaveChangesAsync();
        var updated = await service.AddItemFromCatalogAsync(order.Id, catalogItem.Id, 1);
        var itemId = updated.Items.Single().Id;

        var after = await service.RemoveItemAsync(order.Id, itemId);
        Assert.Empty(after.Items);
    }

    [Fact]
    public async Task ListOrders_PaginatesCorrectly()
    {
        using var ctx = CreateContext(Guid.NewGuid().ToString());
        var service = CreateService(ctx);
        var catalogItem = new Item { Sku = "SKU-TEST-004", Name = "Item", UnitPrice = 1m, IsActive = true };
        ctx.Items.Add(catalogItem);
        await ctx.SaveChangesAsync();
        for (int i = 0; i < 25; i++)
        {
            var o = await service.CreateOrderAsync();
            await service.AddItemFromCatalogAsync(o.Id, catalogItem.Id, 1);
        }
        var (page1, total1) = await service.ListOrdersAsync(null, page: 1, pageSize: 10);
        var (page3, total3) = await service.ListOrdersAsync(null, page: 3, pageSize: 10);

        Assert.Equal(25, total1);
        Assert.Equal(10, page1.Count);
        Assert.Equal(25, total3);
        Assert.Equal(5, page3.Count);
    }

    [Fact]
    public async Task ListOrders_FiltersByStatus()
    {
        using var ctx = CreateContext(Guid.NewGuid().ToString());
        var service = CreateService(ctx);
        var catalogItem = new Item { Sku = "SKU-TEST-005", Name = "Item", UnitPrice = 1m, IsActive = true };
        ctx.Items.Add(catalogItem);
        await ctx.SaveChangesAsync();
        var open1 = await service.CreateOrderAsync();
        var open2 = await service.CreateOrderAsync();
        await service.AddItemFromCatalogAsync(open1.Id, catalogItem.Id, 1);
        await service.AddItemFromCatalogAsync(open2.Id, catalogItem.Id, 1);
        var closed = await service.CreateOrderAsync();
        await service.AddItemFromCatalogAsync(closed.Id, catalogItem.Id, 1);
        await service.CloseOrderAsync(closed.Id);

        var (openList, openTotal) = await service.ListOrdersAsync(OrderStatus.Open, page: 1, pageSize: 10);
        var (closedList, closedTotal) = await service.ListOrdersAsync(OrderStatus.Closed, page: 1, pageSize: 10);

        Assert.Equal(2, openTotal);
        Assert.All(openList, o => Assert.Equal(OrderStatus.Open, o.Status));
        Assert.Equal(1, closedTotal);
        Assert.All(closedList, o => Assert.Equal(OrderStatus.Closed, o.Status));
    }
}