namespace StoreOrdersApi.Contracts;

public class RelatorioVendasDto
{
    public Guid? VendedorId { get; set; }
    public string VendedorNome { get; set; } = string.Empty;
    public int TotalPedidos { get; set; }
    public int PedidosAbertos { get; set; }
    public int PedidosFechados { get; set; }
    public int TotalItens { get; set; }
    public decimal ValorTotal { get; set; }
}