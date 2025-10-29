using Swashbuckle.AspNetCore.Filters;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Infrastructure.SwaggerExamples;

public class PedidoDtoExample : IExamplesProvider<PedidoDto>
{
    public PedidoDto GetExamples() => new()
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
        CriadoEm = DateTime.UtcNow,
        Status = "Aberto",
        Itens = new()
        {
            new PedidoItemDto
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000010"),
                Nome = "Produto A",
                PrecoUnitario = 10.5m,
                Quantidade = 2
            }
        },
        ValorTotal = 21.0m,
        Descricao = "Observações do pedido",
        ClienteId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
        ClienteNome = "João Silva",
        VendedorId = Guid.Parse("00000000-0000-0000-0000-000000000002"),
        VendedorNome = "Maria Souza"
    };
}