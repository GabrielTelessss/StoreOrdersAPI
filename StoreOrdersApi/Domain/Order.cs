using System.ComponentModel.DataAnnotations;

namespace StoreOrdersApi.Domain;

public class Order : IAuditableEntity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();


    public OrderStatus Status { get; private set; } = OrderStatus.Open;

    public List<OrderItem> Items { get; set; } = new();

    public string Description { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public Guid? SellerId { get; set; }
    public Seller? Seller { get; set; }

    // Campos de auditoria
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }
    public string? CriadoPor { get; set; }
    public string? AtualizadoPor { get; set; }

    public void AddItem(string name, decimal unitPrice, int quantity)
    {
        if (Status == OrderStatus.Closed)
            throw new InvalidOperationException("Produtos não podem ser adicionados em pedido fechado.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nome do produto obrigatório.");
        if (unitPrice <= 0)
            throw new ArgumentException("Preço unitário deve ser maior que zero.");
        if (quantity <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.");
        Items.Add(new OrderItem { Name = name, UnitPrice = unitPrice, Quantity = quantity, OrderId = Id });
    }

    public void RemoveItem(Guid itemId)
    {
        if (Status == OrderStatus.Closed)
            throw new InvalidOperationException("Produtos não podem ser removidos de pedido fechado.");
        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
            throw new KeyNotFoundException("Item não encontrado no pedido.");
        Items.Remove(item);
    }

    public void UpdateItem(Guid itemId, string name, decimal unitPrice, int quantity)
    {
        if (Status == OrderStatus.Closed)
            throw new InvalidOperationException("Produtos não podem ser alterados em pedido fechado.");
        var item = Items.FirstOrDefault(i => i.Id == itemId) ?? throw new KeyNotFoundException("Item não encontrado no pedido.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nome do produto obrigatório.");
        if (unitPrice <= 0)
            throw new ArgumentException("Preço unitário deve ser maior que zero.");
        if (quantity <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.");
        item.Name = name;
        item.UnitPrice = unitPrice;
        item.Quantity = quantity;
    }

    public void UpdateStatus(OrderStatus newStatus)
    {
        if (newStatus == Status)
            return; // idempotente

        if (newStatus == OrderStatus.Open)
        {
            if (Status == OrderStatus.Closed)
                throw new InvalidOperationException("Pedido fechado não pode ser reaberto.");
            return; // já está aberto
        }

        if (newStatus == OrderStatus.Closed)
        {
            Close();
            return;
        }
    }

    public void Close()
    {
        if (Status == OrderStatus.Closed)
            return;
        if (Items.Count == 0)
            throw new InvalidOperationException("Um pedido só pode ser fechado com ao menos um produto.");
        Status = OrderStatus.Closed;
    }
}