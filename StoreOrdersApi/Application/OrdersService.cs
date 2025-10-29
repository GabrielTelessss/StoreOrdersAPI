using Microsoft.EntityFrameworkCore;
using StoreOrdersApi.Domain;
using StoreOrdersApi.Infrastructure.Data;

namespace StoreOrdersApi.Application;

public class OrdersService
{
    private readonly AppDbContext _db;

    public OrdersService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Order> CreateOrderAsync()
    {
        var order = new Order();
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<Order> CreateOrderAsync(string descricao, Guid clienteId, Guid vendedorId)
    {
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == clienteId)
            ?? throw new KeyNotFoundException("Cliente não encontrado.");
        var seller = await _db.Sellers.FirstOrDefaultAsync(s => s.Id == vendedorId)
            ?? throw new KeyNotFoundException("Vendedor não encontrado.");

        var order = new Order
        {
            Description = descricao.Trim(),
            CustomerId = customer.Id,
            SellerId = seller.Id
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> GetOrderAsync(Guid id)
    {
        return await _db.Orders.Include(o => o.Items)
                               .Include(o => o.Customer)
                               .Include(o => o.Seller)
                               .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<(IReadOnlyList<Order> items, int total)> ListOrdersAsync(OrderStatus? status, int page, int pageSize)
    {
        var query = _db.Orders.AsNoTracking()
                              .Include(o => o.Items)
                              .Include(o => o.Customer)
                              .Include(o => o.Seller)
                              .AsQueryable();
        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }
        var total = await query.CountAsync();
        var skip = Math.Max(0, (page - 1) * pageSize);
        var items = await query.OrderByDescending(o => o.CriadoEm).Skip(skip).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<Order> AddItemFromCatalogAsync(Guid orderId, Guid itemId, int quantity)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == orderId)
                    ?? throw new KeyNotFoundException("Pedido não encontrado.");
        var catalogItem = await _db.Items.FirstOrDefaultAsync(i => i.Id == itemId)
                    ?? throw new KeyNotFoundException("Item de catálogo não encontrado.");
        order.AddItem(catalogItem.Name, catalogItem.UnitPrice, quantity);
        var newItem = order.Items.Last();
        _db.OrderItems.Add(newItem);
        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<Order> RemoveItemAsync(Guid orderId, Guid itemId)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == orderId)
                    ?? throw new KeyNotFoundException("Pedido não encontrado.");
        var item = order.Items.FirstOrDefault(i => i.Id == itemId) ?? throw new KeyNotFoundException("Item não encontrado no pedido.");
        order.RemoveItem(itemId);
        _db.OrderItems.Remove(item);
        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<Order> UpdateItemAsync(Guid orderId, Guid itemId, string name, decimal unitPrice, int quantity)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == orderId)
                    ?? throw new KeyNotFoundException("Pedido não encontrado.");
        order.UpdateItem(itemId, name, unitPrice, quantity);
        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<Order> UpdateStatusAsync(Guid id, OrderStatus status)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id)
                    ?? throw new KeyNotFoundException("Pedido não encontrado.");

        order.UpdateStatus(status);

        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<Order> CloseOrderAsync(Guid orderId)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == orderId)
                    ?? throw new KeyNotFoundException("Pedido não encontrado.");
        order.Close();
        await _db.SaveChangesAsync();
        return order;
    }

    public async Task<Order> UpdateDetailsAsync(Guid id, string? descricao, Guid? clienteId, Guid? vendedorId)
    {
        var order = await _db.Orders.Include(o => o.Items)
                                    .Include(o => o.Customer)
                                    .Include(o => o.Seller)
                                    .FirstOrDefaultAsync(o => o.Id == id)
                    ?? throw new KeyNotFoundException("Pedido não encontrado.");

        if (order.Status == OrderStatus.Closed)
        {
            throw new InvalidOperationException("Não é possível alterar descrição, cliente ou vendedor de pedidos com status 'Fechado'.");
        }

        if (descricao != null)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentException("Descrição não pode ser vazia.");
            order.Description = descricao.Trim();
        }

        if (clienteId.HasValue)
        {
            var c = await _db.Customers.FirstOrDefaultAsync(x => x.Id == clienteId.Value)
                ?? throw new KeyNotFoundException("Cliente informado não existe.");
            order.CustomerId = c.Id;
        }

        if (vendedorId.HasValue)
        {
            var s = await _db.Sellers.FirstOrDefaultAsync(x => x.Id == vendedorId.Value)
                ?? throw new KeyNotFoundException("Vendedor informado não existe.");
            order.SellerId = s.Id;
        }

        await _db.SaveChangesAsync();
        return order;
    }
}