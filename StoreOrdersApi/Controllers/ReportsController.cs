using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using StoreOrdersApi.Contracts;
using StoreOrdersApi.Domain;
using StoreOrdersApi.Infrastructure.Data;
using System.Globalization;
using System.Text;
using Swashbuckle.AspNetCore.Annotations;

namespace StoreOrdersApi.Controllers;

[ApiController]
[Route("relatorios")]
[Authorize]
[Tags("Reports")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gera relatório de vendas por vendedor com filtros de período e status.
    /// </summary>
    /// <remarks>
    /// Exemplo de uso (CSV):
    /// GET /relatorios/vendas?dataInicio=2024-01-01&amp;dataFim=2024-12-31&amp;status=Closed&amp;formato=csv
    /// 
    /// Exemplo de uso (PDF):
    /// GET /relatorios/vendas?status=Open&amp;formato=pdf
    /// 
    /// Exemplo de resposta (CSV):
    /// VendedorId,VendedorNome,TotalPedidos,PedidosAbertos,PedidosFechados,TotalItens,ValorTotal
    /// 00000000-0000-0000-0000-000000000002,Maria Souza,10,3,7,45,1250.00
    /// 
    /// Observações:
    /// - Envie o cabeçalho de autorização: Authorization: Bearer {token}
    /// - Parâmetro "status" aceita: Open ou Closed
    /// - Parâmetros de data usam o formato yyyy-MM-dd
    /// - Parâmetro "formato" aceita: csv (padrão) ou pdf
    /// </remarks>
    [HttpGet("vendas")]
    [Produces("text/csv", "application/pdf")]
    [SwaggerOperation(Summary = "Relatório de vendas por vendedor", Description = "Gera CSV ou PDF com filtros de período e status.", Tags = new[] { "Reports" })]
    public async Task<IActionResult> RelatorioVendas(
        [FromQuery] DateTime? dataInicio = null,
        [FromQuery] DateTime? dataFim = null,
        [FromQuery] string? status = null,
        [FromQuery] string formato = "csv")
    {
        // Validação do formato
        if (formato.ToLower() != "csv" && formato.ToLower() != "pdf")
        {
            return BadRequest("Formato deve ser 'csv' ou 'pdf'");
        }

        // Validação do status
        OrderStatus? statusEnum = null;
        if (!string.IsNullOrEmpty(status))
        {
            if (!Enum.TryParse<OrderStatus>(status, true, out var parsedStatus))
            {
                return BadRequest("Status deve ser 'Open' ou 'Closed'");
            }
            statusEnum = parsedStatus;
        }

        // Validação de período
        if (dataInicio.HasValue && dataFim.HasValue && dataInicio > dataFim)
        {
            return BadRequest("Data de início deve ser anterior à data de fim");
        }

        // Query base
        var query = _context.Orders
            .Include(o => o.Seller)
            .Include(o => o.Items)
            .AsQueryable();

        // Aplicar filtros
        if (dataInicio.HasValue)
        {
            query = query.Where(o => o.CriadoEm >= dataInicio.Value);
        }

        if (dataFim.HasValue)
        {
            var dataFimFinal = dataFim.Value.Date.AddDays(1); // Incluir todo o dia
            query = query.Where(o => o.CriadoEm < dataFimFinal);
        }

        if (statusEnum.HasValue)
        {
            query = query.Where(o => o.Status == statusEnum.Value);
        }

        // Executar query e agrupar por vendedor
        var orders = await query.ToListAsync();

        var relatorio = orders
            .GroupBy(o => new { 
                VendedorId = o.SellerId, 
                VendedorNome = o.Seller?.Name ?? "Sem Vendedor" 
            })
            .Select(g => new RelatorioVendasDto
            {
                VendedorId = g.Key.VendedorId,
                VendedorNome = g.Key.VendedorNome,
                TotalPedidos = g.Count(),
                PedidosAbertos = g.Count(o => o.Status == OrderStatus.Open),
                PedidosFechados = g.Count(o => o.Status == OrderStatus.Closed),
                TotalItens = g.Sum(o => o.Items.Sum(i => i.Quantity)),
                ValorTotal = g.Sum(o => o.Items.Sum(i => i.UnitPrice * i.Quantity))
            })
            .OrderByDescending(r => r.ValorTotal)
            .ToList();

        if (formato.ToLower() == "csv")
        {
            return GerarCsv(relatorio);
        }
        else
        {
            return GerarPdf(relatorio, dataInicio, dataFim, status);
        }
    }

    private IActionResult GerarCsv(IEnumerable<RelatorioVendasDto> dados)
    {
        var csv = new StringBuilder();
        
        // Cabeçalho
        csv.AppendLine("VendedorId,VendedorNome,TotalPedidos,PedidosAbertos,PedidosFechados,TotalItens,ValorTotal");
        
        // Dados
        foreach (var item in dados)
        {
            csv.AppendLine($"{item.VendedorId},{item.VendedorNome},{item.TotalPedidos},{item.PedidosAbertos},{item.PedidosFechados},{item.TotalItens},{item.ValorTotal:F2}");
        }

        var bytes = Encoding.UTF8.GetBytes(csv.ToString());
        var fileName = $"relatorio_vendas_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        
        return File(bytes, "text/csv", fileName);
    }

    private IActionResult GerarPdf(IEnumerable<RelatorioVendasDto> dados, DateTime? dataInicio, DateTime? dataFim, string? status)
    {
        // Configurar QuestPDF para uso comercial (necessário para versões recentes)
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header()
                    .Text("Relatório de Vendas por Vendedor")
                    .SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(column =>
                    {
                        // Informações do filtro
                        column.Item().Text(text =>
                        {
                            text.Span("Período: ");
                            if (dataInicio.HasValue && dataFim.HasValue)
                            {
                                text.Span($"{dataInicio.Value:dd/MM/yyyy} a {dataFim.Value:dd/MM/yyyy}");
                            }
                            else if (dataInicio.HasValue)
                            {
                                text.Span($"A partir de {dataInicio.Value:dd/MM/yyyy}");
                            }
                            else if (dataFim.HasValue)
                            {
                                text.Span($"Até {dataFim.Value:dd/MM/yyyy}");
                            }
                            else
                            {
                                text.Span("Todos os períodos");
                            }
                        });

                        column.Item().Text(text =>
                        {
                            text.Span("Status: ");
                            text.Span(string.IsNullOrEmpty(status) ? "Todos" : status);
                        });

                        column.Item().Text($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}");

                        column.Item().PaddingTop(20).Table(table =>
                        {
                            // Definir colunas
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Vendedor
                                columns.RelativeColumn(1); // Total Pedidos
                                columns.RelativeColumn(1); // Abertos
                                columns.RelativeColumn(1); // Fechados
                                columns.RelativeColumn(1); // Total Itens
                                columns.RelativeColumn(2); // Valor Total
                            });

                            // Cabeçalho
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Vendedor").SemiBold();
                                header.Cell().Element(CellStyle).Text("Total Pedidos").SemiBold();
                                header.Cell().Element(CellStyle).Text("Abertos").SemiBold();
                                header.Cell().Element(CellStyle).Text("Fechados").SemiBold();
                                header.Cell().Element(CellStyle).Text("Total Itens").SemiBold();
                                header.Cell().Element(CellStyle).Text("Valor Total").SemiBold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                }
                            });

                            // Dados
                            foreach (var item in dados)
                            {
                                table.Cell().Element(CellStyle).Text(item.VendedorNome);
                                table.Cell().Element(CellStyle).Text(item.TotalPedidos.ToString());
                                table.Cell().Element(CellStyle).Text(item.PedidosAbertos.ToString());
                                table.Cell().Element(CellStyle).Text(item.PedidosFechados.ToString());
                                table.Cell().Element(CellStyle).Text(item.TotalItens.ToString());
                                table.Cell().Element(CellStyle).Text($"R$ {item.ValorTotal:N2}");

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                                }
                            }
                        });

                        // Resumo
                        var totalGeral = dados.Sum(d => d.ValorTotal);
                        var totalPedidos = dados.Sum(d => d.TotalPedidos);
                        var totalItens = dados.Sum(d => d.TotalItens);

                        column.Item().PaddingTop(20).Text(text =>
                        {
                            text.Span("RESUMO GERAL").SemiBold().FontSize(12);
                        });

                        column.Item().Text($"Total de Pedidos: {totalPedidos}");
                        column.Item().Text($"Total de Itens: {totalItens}");
                        column.Item().Text($"Valor Total Geral: R$ {totalGeral:N2}").SemiBold();
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                    });
            });
        });

        var pdfBytes = document.GeneratePdf();
        var fileName = $"relatorio_vendas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

        return File(pdfBytes, "application/pdf", fileName);
    }
}